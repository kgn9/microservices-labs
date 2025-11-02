using System.Numerics;

namespace Products.Models;

public record OrderQuery(
    BigInteger[] Ids,
    OrderState State,
    string CreatedBy,
    int Cursor,
    int PageSize);
