using Products.Models.Enums;
using System.Numerics;

namespace Products.Models.Queries;

public record class HistoryItemQuery(
    BigInteger[] Ids,
    OrderHistoryItemKind? Kind,
    int Cursor,
    int PageSize);
