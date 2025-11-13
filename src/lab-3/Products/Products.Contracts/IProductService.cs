using Products.Models.Entities;
using Products.Models.Queries;

namespace Products.Contracts;

public interface IProductService
{
    Task<Product> CreateProduct(string name, decimal price);

    IAsyncEnumerable<Product> QueryProductsAsync(ProductQuery query);
}
