using PaymentManagement.Enums;

namespace PaymentManagement.Models;

public class Payment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; }
    public string TransactionId { get; set; }
    public DateTime PaidAt { get; set; }
}
