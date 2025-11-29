namespace Products.Models.Payloads;

public record class HistoryOrderCreatedPayload(string CreatedBy) : IHistoryItemPayload;
