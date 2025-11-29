using HttpGateway.Models.Enums;

namespace HttpGateway.Models.Entities;

public record class OrderRequest(
    OrderState State,
    string CreateBy,
    DateTime CreatedAt);