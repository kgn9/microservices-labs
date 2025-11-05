using System.Numerics;

namespace Products.Models.Queries;

public record class ProductQuery(
    BigInteger[] Ids,
    int? MinPrice,
    int? MaxPrice,
    string? NameSubstr,
    int Cursor,
    int PageSize);
