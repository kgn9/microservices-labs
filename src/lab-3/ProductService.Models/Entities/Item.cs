using System.Numerics;

namespace Products.Models;

public record Item(
    BigInteger Id,
    BigInteger OrderId,
    BigInteger ProductId,
    int Quantity,
    bool Deleted);