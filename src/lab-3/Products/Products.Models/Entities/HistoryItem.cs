using Products.Models.Enums;
using Products.Models.Payloads;

namespace Products.Models.Entities;

public record class HistoryItem(
    long Id,
    long OrderId,
    OrderHistoryItemKind Kind,
    DateTime CreatedAt,
    IHistoryItemPayload? Payload);
