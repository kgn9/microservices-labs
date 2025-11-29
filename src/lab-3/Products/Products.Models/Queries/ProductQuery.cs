namespace Products.Models.Queries;

public record class ProductQuery(
    long[] Ids,
    decimal? MinPrice,
    decimal? MaxPrice,
    string? NameSubstr,
    int Cursor,
    int PageSize);
