using System.Numerics;

namespace Products.Models;

public record class ProductQuery(
    BigInteger[] Ids,
    int? MinPrice,
    int? MaxPrice,
    string? NameSubstr,
    int Cursor,
    int PageSize);
