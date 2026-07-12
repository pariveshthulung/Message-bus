namespace Shared.Contracts.Models;

public record PaymentCompleted
{
    public Guid OrderId { get; init; }
    public string TransactionId { get; init; }
}
