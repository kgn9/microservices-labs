using Microsoft.Extensions.Options;
using Npgsql;
using Products.Abstractions.Repositories;
using Products.Models;
using System.Data;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Products.DataAccess;

public class OrderHistoryRepository : IOrderHistoryRepository
{
    private readonly NpgsqlDataSourceBuilder _dataSourceBuilder;

    public OrderHistoryRepository(IOptions<DbConnection> options)
    {
        DbConnection parameters = options.Value;
        string connectionString = $"""
            Host = {parameters.Host};
            Username = {parameters.Login};
            Password = {parameters.Password};
            Database = {parameters.Database};
            """;

        _dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        _dataSourceBuilder.MapEnum<OrderHistoryItemKind>(pgName: "order_state");
    }

    public async Task<HistoryItem> AddRecordAsync(BigInteger orderId, OrderHistoryItemKind kind)
    {
        await using NpgsqlDataSource dataSource = _dataSourceBuilder.Build();
        using NpgsqlConnection connection = dataSource.OpenConnection();

        const string sql = """
        INSERT INTO order_history (
            order_id,
            order_history_item_created_at,
            order_history_item_kind,
            order_history_item_payload)
        VALUES (:order_id, :created_at, :kind, :payload)
        RETURNING 
            order_history_item_id,
            order_id,
            order_history_item_created_at,
            order_history_item_kind,
            order_history_item_payload
        """;

        await using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.AddParameter("order_id", orderId);
        command.AddParameter("created_at", DateTime.Now);
        command.AddParameter("kind", kind);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync();

        return new HistoryItem(
            reader.GetInt64("order_id"),
            reader.GetFieldValue<OrderHistoryItemKind>("order_history_item_kind"),
            reader.GetDateTime("order_history_item_created_at"));
    }

    public async IAsyncEnumerable<HistoryItem> QueryHistoryItems(
        HistoryItemQuery query,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await using NpgsqlDataSource dataSource = _dataSourceBuilder.Build();
        await using NpgsqlConnection connection = await dataSource.OpenConnectionAsync(cancellationToken);

        const string sql = """
        SELECT
            order_history_item_id,
            order_id,
            order_history_item_created_at,
            order_history_item_kind,
            order_history_item_payload
        FROM order_history
        WHERE 
            (order_history_item_id > :cursor) AND
            (order_history_item_id = ANY (:ids)) AND
            (order_history_item_kind LIKE :kind)
        ORDER BY order_history_item_id
        LIMIT :page_size;
        """;

        await using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;

        var parameters = new Dictionary<string, object?>()
        {
            { "cursor", query.Cursor },
            { "ids", query.Ids },
            { "kind", query.Kind },
            { "page_size", query.PageSize },
        };

        command.AddParameters(parameters);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return new HistoryItem(
                reader.GetInt64("order_id"),
                reader.GetFieldValue<OrderHistoryItemKind>("order_history_item_kind"),
                reader.GetDateTime("order_history_item_created_at"));
        }
    }
}
