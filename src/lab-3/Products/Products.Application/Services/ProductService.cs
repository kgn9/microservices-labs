using Products.Abstractions.Repositories;
using Products.Contracts;
using Products.Models.Entities;
using Products.Models.Queries;

namespace Products.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Product> CreateProduct(string name, decimal price)
    {
        Product product = new(0, name, price);

        return await _productRepository.CreateProduct(product);
    }

    public async IAsyncEnumerable<Product> QueryProductsAsync(ProductQuery query)
    {
        CancellationTokenSource source = new();
        IAsyncEnumerable<Product> products = _productRepository.QueryProductsAsync(query, source.Token);

        await foreach (Product product in products)
        {
            yield return product;
        }
    }
}
