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
    private readonly NpgsqlDataSource _dataSource;

    public OrderRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task<Order> CreateOrderAsync(Order order, CancellationToken cancellationToken)
    {
        using NpgsqlConnection connection = _dataSource.CreateConnection();

        if (connection.State != ConnectionState.Open)
            await connection.OpenAsync(cancellationToken);

        const string sql = """
        INSERT INTO orders (order_state, order_created_at, order_created_by)
        VALUES (:state, :created_at, :created_by)
        RETURNING order_id, order_state, order_created_at, order_created_by;
        """;

        await using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.AddParameter("state", OrderState.Created);
        command.AddParameter("created_at", DateTime.Now);
        command.AddParameter("created_by", order.CreatedBy);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        await reader.ReadAsync(cancellationToken);

        return new Order(
            reader.GetInt64("order_id"),
            await reader.GetFieldValueAsync<OrderState>("order_state", cancellationToken: cancellationToken),
            reader.GetDateTime("order_created_at"),
            reader.GetString("order_created_by"));
    }

    public async IAsyncEnumerable<Order> QueryOrdersAsync(
        OrderQuery query,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        using NpgsqlConnection connection = _dataSource.CreateConnection();

        if (connection.State != ConnectionState.Open)
            await connection.OpenAsync(cancellationToken);

        const string sql = """
        SELECT order_id, order_state, order_created_at, order_created_by
        FROM orders
        WHERE 
            (order_id > :cursor) AND
            (cardinality(:ids) = 0 OR order_id = ANY (:ids)) AND
            (:created_by IS NULL OR order_created_by LIKE :created_by) AND
            (:state IS NULL OR order_state = :state)
        ORDER BY order_id
        LIMIT :page_size;
        """;

        await using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;

        command.AddParameter("cursor", query.Cursor);
        command.AddParameter("ids", query.Ids);
        command.AddParameter("state", query.State, dataTypeName: "order_state");
        command.AddParameter("created_by", query.CreatedBy, dbType: NpgsqlTypes.NpgsqlDbType.Text);
        command.AddParameter("page_size", query.PageSize);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return new Order(
                reader.GetInt64("order_id"),
                reader.GetFieldValue<OrderState>("order_state"),
                reader.GetDateTime("order_created_at"),
                reader.GetString("order_created_by"));
        }
    }

    public async Task<Order> ChangeOrderStatus(long orderId, OrderState newState, CancellationToken cancellationToken)
    {
        using NpgsqlConnection connection = _dataSource.CreateConnection();

        if (connection.State != ConnectionState.Open)
            await connection.OpenAsync(cancellationToken);

        const string sql = """
        UPDATE orders
        SET order_state = :state
        WHERE order_id = :id
        RETURNING order_id, order_state, order_created_at, order_created_by;
        """;

        await using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.AddParameter("state", newState);
        command.AddParameter("id", orderId);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync();
        await reader.ReadAsync(cancellationToken);

        return new Order(
            reader.GetInt64("order_id"),
            reader.GetFieldValue<OrderState>("order_state"),
            reader.GetDateTime("order_created_at"),
            reader.GetString("order_created_by"));
    }
}