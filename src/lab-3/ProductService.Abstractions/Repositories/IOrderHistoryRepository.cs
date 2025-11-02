using Products.Models;
using System.Numerics;

namespace Products.Abstractions.Repositories;

public interface IOrderHistoryRepository
{
    Task<HistoryItem> AddRecordAsync(BigInteger orderId, OrderHistoryItemKind kind);

    IAsyncEnumerable<HistoryItem> QueryHistoryItems(
        HistoryItemQuery query, CancellationToken cancellationToken);
}
