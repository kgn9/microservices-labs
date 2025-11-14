namespace HttpGateway.Models.Queries;

public record class ProductQuery(
    long[]? Ids,
    int? MinPrice,
    int? MaxPrice,
    string? NameSubstr,
    int Cursor,
    int PageSize);
