namespace SpendSense.App.Interfaces;

public interface IExportService
{
    Task<byte[]> ExportTransactionsCsvAsync(int userId);
}