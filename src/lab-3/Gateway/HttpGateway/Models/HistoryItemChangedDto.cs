namespace HttpGateway.Models;

public record class HistoryItemChangedDto(long ProductId, int QuantityDelta) : IHistoryItemDto;
