using SpendSense.App.DTOs.SavingsGoal;

namespace SpendSense.App.Interfaces;

public interface ISavingsGoalService
{
    Task<List<SavingsGoalResponse>> GetAllAsync(int userId);
    Task<int> CreateAsync(int userId, SavingsGoalRequest request);
    Task AddFundsAsync(int goalId, int userId, decimal amount);
    Task DeleteAsync(int goalId, int userId);
}