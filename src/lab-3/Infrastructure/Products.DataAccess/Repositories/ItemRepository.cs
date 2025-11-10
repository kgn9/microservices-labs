using Npgsql;
using Products.Abstractions.Repositories;
using Products.DataAccess.Extensions;
using Products.Models.Entities;
using Products.Models.Queries;
using System.Data;
using System.Runtime.CompilerServices;

namespace Products.DataAccess.Repositories;

public class ItemRepository : IItemRepository
{
    private readonly NpgsqlConnection _connection;

    public ItemRepository(NpgsqlConnection connection)
    {
        _connection = connection;
    }

    public async Task<Item> AddItemAsync(Item item)
    {
        if (_connection.State != ConnectionState.Open)
            await _connection.OpenAsync();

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

        await using NpgsqlCommand command = _connection.CreateCommand();
        command.CommandText = sql;

        var parameters = new Dictionary<string, object?>()
        {
            { "order_id", item.OrderId },
            { "product_id", item.ProductId },
            { "quantity", item.Quantity },
            { "deleted", item.Deleted },
        };

        command.AddParameters(parameters);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync();
        await reader.ReadAsync();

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
        if (_connection.State != ConnectionState.Open)
            await _connection.OpenAsync(cancellationToken);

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
            (order_id = ANY (:order_ids)) AND
            (product_id = ANY (:product_ids)) AND
            (order_item_deleted = :deleted)
        ORDER BY order_item_id
        LIMIT :page_size;
        """;

        await using NpgsqlCommand command = _connection.CreateCommand();
        command.CommandText = sql;

        var parameters = new Dictionary<string, object?>()
        {
            { "order_id", query.OrderIds },
            { "product_id", query.ProductIds },
            { "deleted", query.Deleted },
        };

        command.AddParameters(parameters);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync();
        await reader.ReadAsync();

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return new Item(
                reader.GetInt64("order_item_id"),
                reader.GetInt64("order_id"),
                reader.GetInt64("product_id"),
                reader.GetInt16("order_item_quantity"));
        }
    }
}
