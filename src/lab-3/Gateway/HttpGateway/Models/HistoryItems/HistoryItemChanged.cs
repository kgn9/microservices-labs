namespace HttpGateway.Models.HistoryItems;

public record class HistoryItemChanged(long ProductId, int QuantityDelta) : HistoryItem;
