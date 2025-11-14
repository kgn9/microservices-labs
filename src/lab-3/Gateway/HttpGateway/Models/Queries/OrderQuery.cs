using HttpGateway.Models.Enums;

namespace HttpGateway.Models.Queries;

public record class OrderQuery(
    int PageSize,
    int Cursor,
    long[]? Ids,
    string? CreatedBy,
    OrderState? State);
