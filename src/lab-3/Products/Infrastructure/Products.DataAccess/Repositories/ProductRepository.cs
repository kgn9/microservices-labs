using Microsoft.Extensions.Options;
using Npgsql;
using Products.Abstractions.Repositories;
using Products.Models;
using System.Data;
using System.Runtime.CompilerServices;

namespace Products.DataAccess;

public class ProductRepository : IProductRepository
{
    private readonly NpgsqlDataSourceBuilder _dataSourceBuilder;

    public ProductRepository(IOptions<DbConnection> options)
    {
        DbConnection parameters = options.Value;
        string connectionString = $"""
            Host = {parameters.Host};
            Username = {parameters.Login};
            Password = {parameters.Password};
            Database = {parameters.Database};
            """;

        _dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
    }

    public async Task<Product> CreateProduct(string name, decimal price)
    {
        await using NpgsqlDataSource dataSource = _dataSourceBuilder.Build();
        using NpgsqlConnection connection = dataSource.OpenConnection();

        const string sql = """
        INSERT INTO products (product_name, product_price)
        VALUES (:name, :price)
        RETURNING product_id, product_name, product_price
        """;

        await using NpgsqlCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.AddParameter("name", name);
        command.AddParameter("price", price);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync();

        return new Product(
            reader.GetInt64("product_id"),
            reader.GetString("product_name"),
            reader.GetDecimal("product_price"));
    }

    public async IAsyncEnumerable<Product> QueryProductsAsync(
        ProductQuery query,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await using NpgsqlDataSource dataSource = _dataSourceBuilder.Build();
        await using NpgsqlConnection connection = await dataSource.OpenConnectionAsync(cancellationToken);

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

        await using NpgsqlCommand command = connection.CreateCommand();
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

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return new Product(
                reader.GetInt64("product_id"),
                reader.GetString("product_name"),
                reader.GetDecimal("product_price"));
        }
    }
}
