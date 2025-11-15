using HttpGateway.Models.Entities;

namespace HttpGateway.Models.QueryResults;

public record class ProductsQueryResult(IEnumerable<ProductResponse> Products);