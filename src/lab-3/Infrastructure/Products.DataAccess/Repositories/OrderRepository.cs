using Npgsql;
using Products.Abstractions.Repositories;
using Products.DataAccess.Extensions;
using Products.Models.Entities;
using Products.Models.Enums;
using Products.Models.Queries;
using System.Data;
using System.Runtime.CompilerServices;

namespace Products.DataAccess.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly NpgsqlConnection _connection;

    public OrderRepository(NpgsqlConnection connection)
    {
        _connection = connection;
    }

    public async Task<Order> CreateOrderAsync(string createdBy)
    {
        if (_connection.State != ConnectionState.Open)
            await _connection.OpenAsync();

        const string sql = """
        INSERT INTO orders (order_state, order_created_at, order_created_by)
        VALUES (:state, :created_at, :created_by)
        RETURNING order_id, order_state, order_created_at, order_created_by;
        """;

        await using NpgsqlCommand command = _connection.CreateCommand();
        command.CommandText = sql;
        command.AddParameter("state", OrderState.Created);
        command.AddParameter("created_at", DateTime.Now);
        command.AddParameter("created_by", createdBy);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync();
        await reader.ReadAsync();

        return new Order(
            reader.GetInt64("order_id"),
            reader.GetFieldValue<OrderState>("order_state"),
            reader.GetDateTime("order_created_at"),
            reader.GetString("order_created_by"));
    }

    public async IAsyncEnumerable<Order> QueryOrdersAsync(
        OrderQuery query,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        if (_connection.State != ConnectionState.Open)
            await _connection.OpenAsync(cancellationToken);

        const string sql = """
        SELECT order_id, order_state, order_created_at, order_created_by
        FROM orders
        WHERE 
            (order_id > :cursor) AND
            (cardinality(:ids) = 0 OR order_id = ANY (:ids)) AND
            (:created_by IS NULL OR order_created_by LIKE :created_by)
            (:state IS NULL OR order_state LIKE :state) AND
        ORDER BY order_id
        LIMIT :page_size;
        """;

        await using NpgsqlCommand command = _connection.CreateCommand();
        command.CommandText = sql;

        var parameters = new Dictionary<string, object?>()
        {
            { "cursor", query.Cursor },
            { "ids", query.Ids },
            { "state", query.State },
            { "created_by", query.CreatedBy },
            { "page_size", query.PageSize },
        };

        command.AddParameters(parameters);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        await reader.ReadAsync();

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return new Order(
                reader.GetInt64("order_id"),
                reader.GetFieldValue<OrderState>("order_state"),
                reader.GetDateTime("order_created_at"),
                reader.GetString("order_created_by"));
        }
    }

    public async Task<Order> ChangeOrderStatus(long orderId, OrderState state)
    {
        if (_connection.State != ConnectionState.Open)
            await _connection.OpenAsync();

        const string sql = """
        UPDATE orders
        SET order_state = :state
        WHERE order_id = :id
        RETURNING order_id, order_state, order_created_at, order_created_by;
        """;

        await using NpgsqlCommand command = _connection.CreateCommand();
        command.CommandText = sql;
        command.AddParameter("state", state);
        command.AddParameter("id", orderId);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync();
        await reader.ReadAsync();

        return new Order(
            reader.GetInt64("order_id"),
            reader.GetFieldValue<OrderState>("order_state"),
            reader.GetDateTime("order_created_at"),
            reader.GetString("order_created_by"));
    }
}