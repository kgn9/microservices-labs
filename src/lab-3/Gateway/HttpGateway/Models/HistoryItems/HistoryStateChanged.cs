using HttpGateway.Models.Enums;

namespace HttpGateway.Models.HistoryItems;

public record class HistoryStateChanged(OrderState CurrentState) : HistoryItem;
