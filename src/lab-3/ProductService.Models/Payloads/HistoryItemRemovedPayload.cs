using System.Numerics;

namespace Products.Models.Payloads;

public record class HistoryItemRemovedPayload(BigInteger ItemId) : IHistoryItemPayload;
