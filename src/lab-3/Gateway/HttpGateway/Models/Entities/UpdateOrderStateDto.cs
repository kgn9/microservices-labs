namespace HttpGateway.Models.Entities;

public record class UpdateOrderStateDto(long OrderId, string NewState);
