using HttpGateway.Models.Enums;

namespace HttpGateway.Models.Queries;

public record class HistoryItemQuery(
    int PageSize,
    int Cursor,
    long[]? Ids,
    OrderHistoryItemKind? Kind);
