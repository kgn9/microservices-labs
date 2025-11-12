using HttpGateway.Models.HistoryItems;

namespace HttpGateway.Models.Entities;

public record class HistoryItemDto
{
    public long Id { get; set; }

    public long OrderId { get; set; }

    public DateTime CreatedAt { get; set; }

    public HistoryItem? Item { get; set; }
}
