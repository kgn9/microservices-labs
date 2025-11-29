using Products.Models.Enums;

namespace Products.Models.Entities;

public record Order(
    long Id,
    OrderState State,
    DateTime CreatedAt,
    string CreatedBy);