namespace HttpGateway.Models.Entities;

public record class ApproveOrderDto(
    long OrderId,
    bool IsApproved,
    string ApprovedBy,
    string FailureReason);
