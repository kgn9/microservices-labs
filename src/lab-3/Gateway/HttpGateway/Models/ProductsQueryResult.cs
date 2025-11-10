namespace HttpGateway.Models;

public record class ProductsQueryResult(IEnumerable<ProductDto> Products);