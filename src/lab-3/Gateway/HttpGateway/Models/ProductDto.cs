namespace HttpGateway.Models;

public record class ProductDto(
    long Id,
    string Name,
    decimal Price);
