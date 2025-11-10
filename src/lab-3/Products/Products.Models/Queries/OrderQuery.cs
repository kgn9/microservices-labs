using Products.Models.Enums;
using System.Numerics;

namespace Products.Models.Queries;

public record OrderQuery(
    BigInteger[] Ids,
    OrderState State,
    string CreatedBy,
    int Cursor,
    int PageSize);
