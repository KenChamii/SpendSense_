namespace SpendSense.App.Interfaces;

public interface ITransactionRepository
{
    Task<List<Models.Transaction>> GetByMonthAsync(int userId, int month, int year);
    Task<List<Models.Transaction>> GetAllAsync(int userId);
    Task<int> InsertAsync(Models.Transaction transaction);
    Task DeleteAsync(int id, int userId);
}