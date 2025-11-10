using Products.Models.Entities;

namespace Products.Contracts;

public interface IProductService
{
    Task<Product> CreateProduct(string name, decimal price);
}
