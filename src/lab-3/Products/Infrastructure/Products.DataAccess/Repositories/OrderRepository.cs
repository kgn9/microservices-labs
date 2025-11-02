using Microsoft.Extensions.Options;
using Npgsql;
using Products.Abstractions.Repositories;
using Products.Models;
using System.Data;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Products.DataAccess;

public class OrderRepository : IOrderRepository
{
    private readonly NpgsqlDataSourceBuilder _dataSourceBuilder;

    public OrderRepository(IOptions<DbConnection> options)
    {
        DbConnection parameters = options.Value;
        string connectionString = $"""
            Host = {parameters.Host};
            Username = {parameters.Login};
            Password = {parameters.Password};
            Database = {parameters.Database};
            """;

        _dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        _dataSourceBuilder.MapEnum<OrderState>(pgName: "order_state");
    }

    public async Task<Order> CreateOrderAsync(string createdBy)
    {
        await using NpgsqlDataSource dataSource = _dataSourceBuilder.Build();
        using NpgsqlConnection connection = dataSource.OpenConnection();

        const string sql = """
        INSERT INTO orders (order_state, order_created_at, order_created_by)
        VALUES (:state, :created_at, :created_by)
        RETURNING order_id, order_state, order_created_at, order_created_by;
        """;

        await using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.AddParameter("state", OrderState.CREATED);
        command.AddParameter("created_at", DateTime.Now);
        command.AddParameter("created_by", createdBy);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync();

        return new Order(
            reader.GetInt64("order_id"),
            reader.GetFieldValue<OrderState>("order_status"),
            reader.GetDateTime("created_at"),
            reader.GetString("created_by"));
    }

    public async IAsyncEnumerable<Order> QueryOrdersAsync(
        OrderQuery query,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await using NpgsqlDataSource dataSource = _dataSourceBuilder.Build();
        await using NpgsqlConnection connection = await dataSource.OpenConnectionAsync(cancellationToken);

        const string sql = """
        SELECT order_id, order_state, order_created_at, order_created_by
        FROM orders
        WHERE 
            (order_id > :cursor) AND
            (order_id = ANY (:ids)) AND
            (order_state LIKE :state) AND
            (order_created_by LIKE :created_by)
        ORDER BY order_id
        LIMIT :page_size;
        """;

        await using NpgsqlCommand command = connection.CreateCommand();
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

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return new Order(
                reader.GetInt64("order_id"),
                reader.GetFieldValue<OrderState>("order_status"),
                reader.GetDateTime("created_at"),
                reader.GetString("created_by"));
        }
    }

    public async Task<Order> ChangeOrderStatus(BigInteger orderId, OrderState state)
    {
        await using NpgsqlDataSource dataSource = _dataSourceBuilder.Build();
        using NpgsqlConnection connection = dataSource.OpenConnection();

        const string sql = """
        UPDATE orders
        SET order_state = :state
        WHERE order_id = :id
        RETURNING order_id, order_state, order_created_at, order_created_by;
        """;

        await using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.AddParameter("state", state);
        command.AddParameter("id", orderId);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync();

        return new Order(
            reader.GetInt64("order_id"),
            reader.GetFieldValue<OrderState>("order_status"),
            reader.GetDateTime("created_at"),
            reader.GetString("created_by"));
    }
}