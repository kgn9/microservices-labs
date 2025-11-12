using Grpc.Clients.Order;

namespace HttpGateway.Models.HistoryItems;

public record class HistoryStateChanged(OrderState CurrentState) : HistoryItem;
