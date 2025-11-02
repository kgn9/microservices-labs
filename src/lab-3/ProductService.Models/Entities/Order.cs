using System.Numerics;

namespace Products.Models;

public record Order(
    BigInteger Id,
    OrderState State,
    DateTime CreatedAt,
    string CreateBy);