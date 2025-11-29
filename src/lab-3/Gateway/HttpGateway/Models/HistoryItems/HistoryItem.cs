using System.Text.Json.Serialization;

namespace HttpGateway.Models.HistoryItems;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(HistoryOrderCreated), typeDiscriminator: "created")]
[JsonDerivedType(typeof(HistoryItemChanged), typeDiscriminator: "item_changed")]
[JsonDerivedType(typeof(HistoryStateChanged), typeDiscriminator: "state_changed")]
public record HistoryItem
{
    public long Id { get; set; }

    public long OrderId { get; set; }

    public DateTime CreatedAt { get; set; }
}