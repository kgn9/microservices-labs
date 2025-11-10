using Products.Models.Enums;

namespace Products.Models.Payloads;

public record class HistoryStateChangedPayload(
    OrderState CurrentState) : IHistoryItemPayload;
