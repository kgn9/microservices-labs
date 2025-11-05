using System.Numerics;

namespace Products.Models.Entities;

public record Product(
    BigInteger Id,
    string Name,
    decimal Price);
