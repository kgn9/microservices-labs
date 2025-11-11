using Grpc.Clients.Order;

namespace HttpGateway.Models.HistoryItems;

public record class HistoryStateChangedDto(OrderState CurrentState) : IHistoryItemDto;
