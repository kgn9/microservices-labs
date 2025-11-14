using Products.Models.Entities;
using Products.Models.Queries;

namespace Products.Abstractions.Repositories;

public interface IProductRepository
{
    Task<Product> CreateProduct(Product product, CancellationToken cancellationToken);

    IAsyncEnumerable<Product> QueryProductsAsync(
        ProductQuery query, CancellationToken cancellationToken);
}
