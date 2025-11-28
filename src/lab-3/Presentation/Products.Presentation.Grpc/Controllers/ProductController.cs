using Grpc.Core;
using Grpc.Servers.Product;
using Microsoft.IdentityModel.Tokens;
using Products.Contracts;
using Products.Models.Entities;
using Products.Models.Queries;

namespace Products.Presentation.Grpc.Controllers;

public class ProductController : ProductService.ProductServiceBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    public override async Task<CreateProductResponse> CreateProduct(
        CreateProductRequest request,
        ServerCallContext context)
    {
        Product product = await _productService.CreateProduct(request.Name, decimal.Parse(request.Price), context.CancellationToken);

        return new CreateProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price.ToString(),
        };
    }

    public override async Task QueryProducts(
        QueryProductsRequest request,
        IServerStreamWriter<QueryProductsResponse> responseStream,
        ServerCallContext context)
    {
        ProductQuery query = new(
            request.Ids.ToArray(),
            request.MinPrice == 0 ? null : request.MinPrice,
            request.MaxPrice == 0 ? null : request.MaxPrice,
            request.NameSubstr.IsNullOrEmpty() ? null : request.NameSubstr,
            request.Cursor,
            request.PageSize);

        IAsyncEnumerable<Product> products = _productService.QueryProductsAsync(query, context.CancellationToken);

        await foreach (Product product in products)
        {
            await responseStream.WriteAsync(new QueryProductsResponse
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price.ToString(),
            });
        }
    }
}
