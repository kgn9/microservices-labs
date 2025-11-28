using System.Text.Json.Serialization;

namespace Products.Models.Payloads;

[JsonDerivedType(typeof(HistoryOrderCreatedPayload), typeDiscriminator: "created")]
[JsonDerivedType(typeof(HistoryItemAddedPayload), typeDiscriminator: "item_added")]
[JsonDerivedType(typeof(HistoryItemRemovedPayload), typeDiscriminator: "item_removed")]
[JsonDerivedType(typeof(HistoryStateChangedPayload), typeDiscriminator: "state_changed")]
[JsonDerivedType(typeof(HistoryProcessingStateChangedPayload), typeDiscriminator: "processing_state")]
public interface IHistoryItemPayload;
