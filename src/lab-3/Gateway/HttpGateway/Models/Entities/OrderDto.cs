using HttpGateway.Models.Enums;

namespace HttpGateway.Models.Entities;

public record class OrderDto(
    long Id,
    OrderState State,
    string CreateBy,
    DateTime CreatedAt);