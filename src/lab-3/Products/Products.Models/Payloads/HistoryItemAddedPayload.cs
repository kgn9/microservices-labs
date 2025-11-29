namespace Products.Models.Payloads;

public record class HistoryItemAddedPayload(long ItemId) : IHistoryItemPayload;