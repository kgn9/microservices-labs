using HttpGateway.Models.Entities;

namespace HttpGateway.Models.QueryResults;

public record class HistoryQueryResult(IEnumerable<HistoryItemDto> Items);
