using Products.Models.Entities;
using Products.Models.Enums;
using Products.Models.Payloads;
using Products.Models.Queries;
using System.Numerics;

namespace Products.Abstractions.Repositories;

public interface IOrderHistoryRepository
{
    Task<HistoryItem> AddRecordAsync(BigInteger orderId, OrderHistoryItemKind kind, IHistoryItemPayload payload);

    IAsyncEnumerable<HistoryItem> QueryHistoryItems(
        HistoryItemQuery query, CancellationToken cancellationToken);
}
