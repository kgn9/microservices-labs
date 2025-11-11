using HttpGateway.Models.HistoryItems;

namespace HttpGateway.Models.QueryResults;

public record class HistoryQueryResult(IEnumerable<IHistoryItemDto> Items);
