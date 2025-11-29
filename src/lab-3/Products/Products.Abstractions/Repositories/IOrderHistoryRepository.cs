using Products.Models.Entities;
using Products.Models.Enums;
using Products.Models.Payloads;
using Products.Models.Queries;

namespace Products.Abstractions.Repositories;

public interface IOrderHistoryRepository
{
    Task<HistoryItem> AddRecordAsync(
        long orderId,
        OrderHistoryItemKind kind,
        IHistoryItemPayload payload,
        CancellationToken cancellationToken);

    IAsyncEnumerable<HistoryItem> QueryHistoryItems(
        HistoryItemQuery query, CancellationToken cancellationToken);
}
