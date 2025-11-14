using Npgsql;
using NpgsqlTypes;
using Products.Abstractions.Repositories;
using Products.DataAccess.Extensions;
using Products.Models.Entities;
using Products.Models.Queries;
using System.Data;
using System.Runtime.CompilerServices;

namespace Products.DataAccess.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly NpgsqlConnection _connection;

    public ProductRepository(NpgsqlConnection connection)
    {
        _connection = connection;
    }

    public async Task<Product> CreateProduct(Product product, CancellationToken cancellationToken)
    {
        if (_connection.State != ConnectionState.Open)
            await _connection.OpenAsync(cancellationToken);

        const string sql = """
        INSERT INTO products (product_name, product_price)
        VALUES (:name, :price)
        RETURNING product_id, product_name, product_price
        """;

        await using NpgsqlCommand command = _connection.CreateCommand();
        command.CommandText = sql;
        command.AddParameter("name", product.Name);
        command.AddParameter("price", product.Price);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        await reader.ReadAsync(cancellationToken);

        return new Product(
            reader.GetInt64("product_id"),
            reader.GetString("product_name"),
            reader.GetDecimal("product_price"));
    }

    public async IAsyncEnumerable<Product> QueryProductsAsync(
        ProductQuery query,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        if (_connection.State != ConnectionState.Open)
            await _connection.OpenAsync(cancellationToken);

        const string sql = """
        SELECT product_id, product_name, product_price
        FROM products
        WHERE 
            (product_id > :cursor) AND
            (cardinality(:ids) = 0 OR product_id = ANY (:ids)) AND
            (:min_price IS NULL OR product_price > :min_price) AND
            (:max_price IS NULL OR product_price < :max_price) AND
            (:name_substr IS NULL OR product_name LIKE :name_substr)
        ORDER BY product_id
        LIMIT :page_size;
        """;

        await using NpgsqlCommand command = _connection.CreateCommand();
        command.CommandText = sql;

        command.AddParameter("cursor", query.Cursor);
        command.AddParameter("ids", query.Ids, dbType: NpgsqlDbType.Array | NpgsqlDbType.Bigint);
        command.AddParameter("min_price", query.MinPrice, dbType: NpgsqlDbType.Money);
        command.AddParameter("max_price", query.MaxPrice, dbType: NpgsqlDbType.Money);
        command.AddParameter("name_substr", query.NameSubstr, dbType: NpgsqlDbType.Text);
        command.AddParameter("page_size", query.PageSize);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return new Product(
                reader.GetInt64("product_id"),
                reader.GetString("product_name"),
                reader.GetDecimal("product_price"));
        }
    }
}
