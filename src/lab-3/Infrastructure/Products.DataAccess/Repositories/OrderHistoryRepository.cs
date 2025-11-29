using Npgsql;
using Products.Abstractions.Repositories;
using Products.DataAccess.Extensions;
using Products.Models.Entities;
using Products.Models.Enums;
using Products.Models.Payloads;
using Products.Models.Queries;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace Products.DataAccess.Repositories;

public class OrderHistoryRepository : IOrderHistoryRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public OrderHistoryRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task<HistoryItem> AddRecordAsync(
        long orderId,
        OrderHistoryItemKind kind,
        IHistoryItemPayload payload,
        CancellationToken cancellationToken)
    {
        using NpgsqlConnection connection = _dataSource.CreateConnection();

        if (connection.State != ConnectionState.Open)
            await connection.OpenAsync(cancellationToken);

        const string sql = """
        INSERT INTO order_history (
            order_id,
            order_history_item_created_at,
            order_history_item_kind,
            order_history_item_payload)
        VALUES (:order_id, :created_at, :kind, :payload::jsonb)
        RETURNING 
            order_history_item_id,
            order_id,
            order_history_item_created_at,
            order_history_item_kind,
            order_history_item_payload
        """;

        string serializedPayload = JsonSerializer.Serialize(payload);

        await using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.AddParameter("order_id", orderId);
        command.AddParameter("created_at", DateTime.Now);
        command.AddParameter("kind", kind);
        command.AddParameter("payload", serializedPayload);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        await reader.ReadAsync(cancellationToken);

        IHistoryItemPayload? deserializedPayload = JsonSerializer
            .Deserialize<IHistoryItemPayload>(reader.GetString("order_history_item_payload"));

        return new HistoryItem(
            reader.GetInt64("order_history_item_id"),
            reader.GetInt64("order_id"),
            reader.GetFieldValue<OrderHistoryItemKind>("order_history_item_kind"),
            reader.GetDateTime("order_history_item_created_at"),
            deserializedPayload);
    }

    public async IAsyncEnumerable<HistoryItem> QueryHistoryItems(
        HistoryItemQuery query,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        using NpgsqlConnection connection = _dataSource.CreateConnection();

        if (connection.State != ConnectionState.Open)
            await connection.OpenAsync(cancellationToken);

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
            (cardinality(:ids) = 0 OR order_id = ANY (:ids)) AND
            (:kind IS NULL OR order_history_item_kind = :kind)
        ORDER BY order_history_item_id
        LIMIT :page_size;
        """;

        await using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;

        command.AddParameter("cursor", query.Cursor);
        command.AddParameter("ids", query.Ids);
        command.AddParameter("kind", query.Kind, dataTypeName: "order_history_item_kind");
        command.AddParameter("page_size", query.PageSize);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            IHistoryItemPayload? deserializedPayload = JsonSerializer
                .Deserialize<IHistoryItemPayload>(reader.GetString("order_history_item_payload"));

            Console.WriteLine(reader.GetString("order_history_item_kind"));

            yield return new HistoryItem(
                reader.GetInt64("order_history_item_id"),
                reader.GetInt64("order_id"),
                reader.GetFieldValue<OrderHistoryItemKind>("order_history_item_kind"),
                reader.GetDateTime("order_history_item_created_at"),
                deserializedPayload);
        }
    }
}
