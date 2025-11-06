using Products.Models.Enums;
using Products.Models.Payloads;
using System.Numerics;

namespace Products.Models.Entities;

public record class HistoryItem(
    BigInteger Id,
    BigInteger OrderId,
    OrderHistoryItemKind Kind,
    DateTime CreatedAt,
    IHistoryItemPayload? Payload);
