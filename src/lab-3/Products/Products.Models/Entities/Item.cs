using System.Numerics;

namespace Products.Models.Entities;

public record Item(
    BigInteger Id,
    BigInteger OrderId,
    BigInteger ProductId,
    int Quantity)
{
    public bool Deleted { get; set; } = false;
}