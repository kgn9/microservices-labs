using Products.Abstractions.Repositories;
using Products.Contracts;
using Products.Models.Entities;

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
        return await _productRepository.CreateProduct(name, price);
    }
}
