using Products.Models.Enums;
using System.Numerics;

namespace Products.Models.Entities;

public record Order(
    BigInteger Id,
    OrderState State,
    DateTime CreatedAt,
    string CreateBy);