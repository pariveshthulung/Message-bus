namespace Shared.Contracts.Models;

public record OrderCreated
{
    public int OrderId { get; init; }
    public int CustomerId { get; init; }
    public decimal TotalAmount { get; init; }
    public List<OrderItemMessage> Items { get; init; }
}
