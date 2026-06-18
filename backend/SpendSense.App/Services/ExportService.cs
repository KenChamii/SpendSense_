using System.Globalization;
using System.Text;
using SpendSense.App.Interfaces;

namespace SpendSense.App.Services;

public class ExportService : IExportService
{
    private readonly ITransactionService _transactions;
    public ExportService(ITransactionService transactions) => _transactions = transactions;

    public async Task<byte[]> ExportTransactionsCsvAsync(int userId)
    {
        var transactions = await _transactions.GetAllAsync(userId);
        var sb = new StringBuilder();
        sb.AppendLine("Date,Type,Category,Amount,Description,Recurring");

        foreach (var t in transactions)
        {
            sb.AppendLine(string.Join(",",
                t.TransactionDate.ToString("yyyy-MM-dd"),
                t.Type,
                $"\"{t.CategoryName}\"",
                t.Amount.ToString("F2", CultureInfo.InvariantCulture),
                $"\"{t.Description?.Replace("\"", "'")}\"",
                t.IsRecurring ? "Yes" : "No"
            ));
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }
}