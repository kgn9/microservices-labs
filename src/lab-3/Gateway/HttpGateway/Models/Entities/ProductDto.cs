namespace HttpGateway.Models.Entities;

public record class ProductDto(
    long Id,
    string Name,
    decimal Price);
