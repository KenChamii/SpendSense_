namespace SpendSense.App.Interfaces;

public interface IBudgetRepository
{
    Task<List<Models.Budget>> GetWithSpendingAsync(int userId, int month, int year);
    Task UpsertAsync(int userId, int categoryId, decimal amount, int month, int year);
    Task DeleteAsync(int id, int userId);
}