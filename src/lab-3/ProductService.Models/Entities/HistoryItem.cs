using System.Numerics;

namespace Products.Models;

public record class HistoryItem(BigInteger Id, OrderHistoryItemKind Kind, DateTime CreatedAt);
