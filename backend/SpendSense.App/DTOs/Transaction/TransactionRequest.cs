namespace SpendSense.App.DTOs.Transaction;

public class TransactionRequest
{
    public int CategoryId { get; set; }
    public decimal Amount { get; set; }
    public string Type { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateOnly TransactionDate { get; set; }
    public bool IsRecurring { get; set; }
}