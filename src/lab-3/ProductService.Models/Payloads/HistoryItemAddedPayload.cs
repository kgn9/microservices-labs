using System.Numerics;

namespace Products.Models.Payloads;

public record class HistoryItemAddedPayload(BigInteger HistoryItemId) : IHistoryItemPayload;