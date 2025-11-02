using System.Numerics;

namespace Products.Models;

public record Product(
    BigInteger Id,
    string Name,
    decimal Price);
