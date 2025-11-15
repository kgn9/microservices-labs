namespace HttpGateway.Models.Entities;

public record class ProductResponse(
    long Id,
    string Name,
    decimal Price);