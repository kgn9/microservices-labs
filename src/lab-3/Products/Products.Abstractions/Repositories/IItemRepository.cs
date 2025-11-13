using Products.Models.Entities;
using Products.Models.Queries;

namespace Products.Abstractions.Repositories;

public interface IItemRepository
{
    Task<Item> AddItemAsync(Item item);

    IAsyncEnumerable<Item> QueryItems(
        ItemQuery query, CancellationToken cancellationToken);

    Task RemoveItemAsync(long itemId);
}
