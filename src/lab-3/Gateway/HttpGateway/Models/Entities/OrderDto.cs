using HttpGateway.Models.Enums;

namespace HttpGateway.Models.Entities;

public record class OrderDto(
    OrderState State,
    string CreateBy,
    DateTime CreatedAt);