using System.Text.Json.Serialization;

namespace HttpGateway.Models;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(HistoryOrderCreatedDto), typeDiscriminator: "created")]
[JsonDerivedType(typeof(HistoryItemChangedDto), typeDiscriminator: "item_changed")]
[JsonDerivedType(typeof(HistoryStateChangedDto), typeDiscriminator: "state_changed")]
public abstract record IHistoryItemDto;