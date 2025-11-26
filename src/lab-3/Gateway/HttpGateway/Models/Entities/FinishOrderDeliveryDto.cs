namespace HttpGateway.Models.Entities;

public record class FinishOrderDeliveryDto(long OrderId, bool IsSuccessful, string FailureReason);
