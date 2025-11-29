namespace Products.Models.Payloads;

public record class HistoryItemRemovedPayload(long ItemId) : IHistoryItemPayload;
