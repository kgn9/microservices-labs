using System.Numerics;

namespace Products.Models;

public record class HistoryItemQuery(
    BigInteger[] Ids,
    OrderHistoryItemKind Kind,
    int Cursor,
    int PageSize);
