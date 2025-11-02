using System.Numerics;

namespace Products.Models;

public record class ItemQuery(
    BigInteger[] OrderIds,
    BigInteger[] ProductIds,
    bool Deleted,
    int Cursor,
    int PageSize);