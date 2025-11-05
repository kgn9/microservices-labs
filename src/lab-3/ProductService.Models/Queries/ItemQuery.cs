using System.Numerics;

namespace Products.Models.Queries;

public record class ItemQuery(
    BigInteger[] OrderIds,
    BigInteger[] ProductIds,
    bool Deleted,
    int Cursor,
    int PageSize);