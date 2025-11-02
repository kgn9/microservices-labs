using Products.Models;

namespace Products.Contracts;

public interface IProductService
{
    Task<Product> CreateProduct(string name, decimal price);
}
