namespace HttpGateway.Models;

public record class UpdateOrderStateDto(long OrderId, string NewState);
