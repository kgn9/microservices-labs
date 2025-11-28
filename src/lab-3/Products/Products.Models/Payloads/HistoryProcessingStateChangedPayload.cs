using Products.Models.Enums;

namespace Products.Models.Payloads;

public record class HistoryProcessingStateChangedPayload(string ProcessingState) : IHistoryItemPayload
{
    public OrderState CurrentState { get; private set; } = OrderState.Processing;
}
