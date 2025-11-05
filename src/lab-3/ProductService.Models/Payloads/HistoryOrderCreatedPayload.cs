using System.Numerics;

namespace Products.Models.Payloads;

public record class HistoryOrderCreatedPayload(BigInteger OrderId) : IHistoryItemPayload;
