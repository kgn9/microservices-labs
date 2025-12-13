using Grpc.Clients.Product;
using Grpc.Core;
using HttpGateway.Models.Entities;
using HttpGateway.Models.Queries;
using System.Runtime.CompilerServices;

namespace HttpGateway.Clients;

public class ProductClient
{
    private readonly ProductService.ProductServiceClient _client;

    public ProductClient(ProductService.ProductServiceClient client)
    {
        _client = client;
    }

    public async Task<ProductResponse> CreateProductAsync(ProductDto productDto, CancellationToken cancellationToken)
    {
        CreateProductResponse response = await _client.CreateProductAsync(
            new CreateProductRequest
            {
                Name = productDto.Name,
                Price = productDto.Price.ToString(),
            },
            cancellationToken: cancellationToken);

        return new ProductResponse(
            response.Id,
            response.Name,
            decimal.Parse(response.Price));
    }

    public async IAsyncEnumerable<ProductResponse> QueryProductsAsync(ProductQuery query, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        AsyncServerStreamingCall<QueryProductsResponse> stream = _client.QueryProducts(
            new QueryProductsRequest
            {
                PageSize = query.PageSize,
                Cursor = query.Cursor,
                MinPrice = query.MinPrice is null ? 0 : query.MinPrice.Value,
                MaxPrice = query.MaxPrice is null ? 0 : query.MaxPrice.Value,
                NameSubstr = query.NameSubstr is null ? string.Empty : query.NameSubstr,
                Ids = { query.Ids ?? Array.Empty<long>() },
            });

        await foreach (QueryProductsResponse? response in stream.ResponseStream.ReadAllAsync(cancellationToken: cancellationToken))
        {
            yield return new ProductResponse(
                response.Id,
                response.Name,
                response.Price);
        }
    }
}
