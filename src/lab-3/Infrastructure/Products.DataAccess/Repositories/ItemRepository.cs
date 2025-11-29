using Npgsql;
using NpgsqlTypes;
using Products.Abstractions.Repositories;
using Products.DataAccess.Extensions;
using Products.Models.Entities;
using Products.Models.Queries;
using System.Data;
using System.Runtime.CompilerServices;

namespace Products.DataAccess.Repositories;

public class ItemRepository : IItemRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public ItemRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task<Item> AddItemAsync(Item item, CancellationToken cancellationToken)
    {
        using NpgsqlConnection connection = _dataSource.CreateConnection();

        if (connection.State != ConnectionState.Open)
            await connection.OpenAsync(cancellationToken);

        const string sql = """
        INSERT INTO order_items (
            order_id,
            product_id,
            order_item_quantity,
            order_item_deleted)
        VALUES (:order_id, :product_id, :quantity, :deleted)
        RETURNING 
            order_item_id,
            order_id,
            product_id,
            order_item_quantity,
            order_item_deleted
        """;

        await using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;

        command.AddParameter("order_id", item.OrderId);
        command.AddParameter("product_id", item.ProductId);
        command.AddParameter("quantity", item.Quantity);
        command.AddParameter("deleted", item.Deleted);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        await reader.ReadAsync(cancellationToken);

        return new Item(
            reader.GetInt64("order_item_id"),
            reader.GetInt64("order_id"),
            reader.GetInt64("product_id"),
            reader.GetInt16("order_item_quantity"));
    }

    public async IAsyncEnumerable<Item> QueryItems(
        ItemQuery query,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        using NpgsqlConnection connection = _dataSource.CreateConnection();

        if (connection.State != ConnectionState.Open)
            await connection.OpenAsync(cancellationToken);

        const string sql = """
        SELECT
            order_item_id,
            order_id,
            product_id,
            order_item_quantity,
            order_item_deleted
        FROM order_items
        WHERE 
            (order_item_id > :cursor) AND
            (cardinality(:order_ids) = 0 OR order_id = ANY (:order_ids)) AND
            (cardinality(:product_ids) = 0 OR product_id = ANY (:product_ids)) AND
            (:deleted IS NULL OR order_item_deleted = :deleted)
        ORDER BY order_item_id
        LIMIT :page_size;
        """;

        await using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;

        command.AddParameter("cursor", query.Cursor);
        command.AddParameter("order_ids", query.OrderIds, dbType: NpgsqlDbType.Array | NpgsqlDbType.Bigint);
        command.AddParameter("product_ids", query.ProductIds, dbType: NpgsqlDbType.Array | NpgsqlDbType.Bigint);
        command.AddParameter("deleted", query.Deleted, dbType: NpgsqlDbType.Boolean);
        command.AddParameter("page_size", query.PageSize);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return new Item(
                reader.GetInt64("order_item_id"),
                reader.GetInt64("order_id"),
                reader.GetInt64("product_id"),
                reader.GetInt16("order_item_quantity"));
        }
    }

    public async Task RemoveItemAsync(long itemId, CancellationToken cancellationToken)
    {
        using NpgsqlConnection connection = _dataSource.CreateConnection();

        if (connection.State != ConnectionState.Open)
            await connection.OpenAsync(cancellationToken);

        const string sql = """
        UPDATE order_items
        SET order_item_deleted = TRUE
        WHERE order_item_id = :id
        """;

        await using NpgsqlCommand command = connection.CreateCommand();

        command.CommandText = sql;

        command.AddParameter("id", itemId);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
