using Npgsql;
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

    public async Task<Product> CreateProduct(string name, decimal price)
    {
        if (_connection.State != ConnectionState.Open)
            await _connection.OpenAsync();

        const string sql = """
        INSERT INTO products (product_name, product_price)
        VALUES (:name, :price)
        RETURNING product_id, product_name, product_price
        """;

        await using NpgsqlCommand command = _connection.CreateCommand();
        command.CommandText = sql;
        command.AddParameter("name", name);
        command.AddParameter("price", price);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync();
        await reader.ReadAsync();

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
            (product_id = ANY (:ids)) AND
            (product_price > :min_price) AND
            (product_price < :max_price) AND
            (product_name LIKE '%' + :name_substr + '%')
        ORDER BY product_id
        LIMIT :page_size;
        """;

        await using NpgsqlCommand command = _connection.CreateCommand();
        command.CommandText = sql;

        var parameters = new Dictionary<string, object?>()
        {
            { "cursor", query.Cursor },
            { "ids", query.Ids },
            { "min_price", query.MinPrice },
            { "max_price", query.MaxPrice },
            { "name_substr", query.NameSubstr },
            { "page_size", query.PageSize },
        };

        command.AddParameters(parameters);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        await reader.ReadAsync();

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return new Product(
                reader.GetInt64("product_id"),
                reader.GetString("product_name"),
                reader.GetDecimal("product_price"));
        }
    }
}
