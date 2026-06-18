namespace SpendSense.App.Interfaces;

public interface ISavingsGoalRepository
{
    Task<List<Models.SavingsGoal>> GetAllAsync(int userId);
    Task<int> InsertAsync(Models.SavingsGoal goal);
    Task AddFundsAsync(int id, int userId, decimal amount);
    Task DeleteAsync(int id, int userId);
}