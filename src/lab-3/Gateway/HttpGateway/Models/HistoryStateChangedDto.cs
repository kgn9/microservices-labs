using Grpc.Clients.Order;

namespace HttpGateway.Models;

public record class HistoryStateChangedDto(OrderState CurrentState) : IHistoryItemDto;
