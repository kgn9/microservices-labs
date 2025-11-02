using Products.Models;

namespace Products.Abstractions.Repositories;

public interface IProductRepository
{
    Task<Product> CreateProduct(string name, decimal price);

    IAsyncEnumerable<Product> QueryProductsAsync(
        ProductQuery query, CancellationToken cancellationToken);
}
