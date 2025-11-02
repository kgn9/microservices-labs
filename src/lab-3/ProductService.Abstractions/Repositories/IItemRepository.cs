using Products.Models;

namespace Products.Abstractions.Repositories;

public interface IItemRepository
{
    Task<Item> AddItemAsync(Item item);

    IAsyncEnumerable<Item> QueryItems(
        ItemQuery query, CancellationToken cancellationToken);
}
