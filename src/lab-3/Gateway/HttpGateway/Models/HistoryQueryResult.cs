namespace HttpGateway.Models;

public record class HistoryQueryResult(IEnumerable<IHistoryItemDto> Items);
