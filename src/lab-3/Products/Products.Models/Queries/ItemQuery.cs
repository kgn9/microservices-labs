namespace Products.Models.Queries;

public record class ItemQuery(
    long[] OrderIds,
    long[] ProductIds,
    bool? Deleted,
    int Cursor,
    int PageSize);