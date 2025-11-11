namespace Products.Models.Entities;

public record Item(
    long Id,
    long OrderId,
    long ProductId,
    int Quantity)
{
    public bool Deleted { get; set; } = false;
}