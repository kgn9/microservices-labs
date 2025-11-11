using Grpc.Clients.Order;

namespace HttpGateway.Models.Entities;

public record class OrderDto(
    long Id,
    OrderState State,
    string CreateBy,
    DateTime CreatedAt);