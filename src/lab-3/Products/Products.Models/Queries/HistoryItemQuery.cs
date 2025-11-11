using Products.Models.Enums;

namespace Products.Models.Queries;

public record class HistoryItemQuery(
    long[] Ids,
    OrderHistoryItemKind? Kind,
    int Cursor,
    int PageSize);
