using Grpc.Clients.Product;
using Grpc.Core;
using Grpc.Net.Client;
using HttpGateway.Models;

namespace HttpGateway.Clients;

public class ProductClient
{
    private readonly ProductService.ProductServiceClient _client;

    public ProductClient()
    {
        using var channel = GrpcChannel.ForAddress("http://localhost:8081");

        _client = new(channel);
    }

    public async Task<ProductDto> CreateProductAsync(ProductDto productDto)
    {
        CreateProductResponse response = await _client.CreateProductAsync(
            new CreateProductRequest
            {
                Name = productDto.Name,
                Price = (long)productDto.Price,
            });

        return new ProductDto(
            response.Id,
            response.Name,
            response.Price);
    }

    public async IAsyncEnumerable<ProductDto> QueryProductsAsync(int pageSize)
    {
        AsyncServerStreamingCall<QueryProductsResponse> stream = _client.QueryProducts(
            new QueryProductsRequest
            {
                PageSize = pageSize,
            });

        await foreach (QueryProductsResponse? response in stream.ResponseStream.ReadAllAsync())
        {
            yield return new ProductDto(
                response.Id,
                response.Name,
                response.Price);
        }
    }
}
