using Products.Abstractions.Repositories;
using Products.Contracts;
using Products.Models.Entities;
using Products.Models.Queries;
using System.Runtime.CompilerServices;

namespace Products.Application.Services;

public class ProductService : IProductService
{
    private const int IdPlaceholder = 0;

    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Product> CreateProduct(string name, decimal price, CancellationToken cancellationToken)
    {
        Product product = new(IdPlaceholder, name, price);

        return await _productRepository.CreateProduct(product, cancellationToken);
    }

    public async IAsyncEnumerable<Product> QueryProductsAsync(ProductQuery query, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        IAsyncEnumerable<Product> products = _productRepository.QueryProductsAsync(query, cancellationToken);

        await foreach (Product product in products)
        {
            yield return product;
        }
    }
}
