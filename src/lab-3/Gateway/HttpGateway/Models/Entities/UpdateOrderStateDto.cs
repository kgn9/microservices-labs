using HttpGateway.Models.Enums;

namespace HttpGateway.Models.Entities;

public record class UpdateOrderStateDto(long OrderId, OrderState NewState);
