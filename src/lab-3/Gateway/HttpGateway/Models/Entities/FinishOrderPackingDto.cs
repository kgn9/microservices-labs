namespace HttpGateway.Models.Entities;

public record class FinishOrderPackingDto(long OrderId, bool IsSuccessful, string FailureReason);
