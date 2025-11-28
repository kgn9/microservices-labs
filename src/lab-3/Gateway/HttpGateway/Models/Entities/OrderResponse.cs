using HttpGateway.Models.Enums;

namespace HttpGateway.Models.Entities;

public record class OrderResponse(
    long Id,
    OrderState State,
    string CreateBy,
    DateTime CreatedAt);