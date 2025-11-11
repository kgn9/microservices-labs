namespace HttpGateway.Models.HistoryItems;

public record class HistoryItemChangedDto(long ProductId, int QuantityDelta) : IHistoryItemDto;
