namespace Shared.Contracts.Models;

public record OrderItemMessage
{
    public int ProductId { get; init; }
    public int Quantity { get; init; }
}
