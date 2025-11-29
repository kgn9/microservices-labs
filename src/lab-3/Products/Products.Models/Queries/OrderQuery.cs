using Products.Models.Enums;

namespace Products.Models.Queries;

public record OrderQuery(
    long[] Ids,
    OrderState? State,
    string? CreatedBy,
    int Cursor,
    int PageSize);
