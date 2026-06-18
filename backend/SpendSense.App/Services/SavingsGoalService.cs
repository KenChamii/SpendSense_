using SpendSense.App.DTOs.SavingsGoal;
using SpendSense.App.Interfaces;
using SpendSense.App.Models;

namespace SpendSense.App.Services;

public class SavingsGoalService : ISavingsGoalService
{
    private readonly ISavingsGoalRepository _repo;
    public SavingsGoalService(ISavingsGoalRepository repo) => _repo = repo;

    public async Task<List<SavingsGoalResponse>> GetAllAsync(int userId)
    {
        var goals = await _repo.GetAllAsync(userId);
        return goals.Select(g => new SavingsGoalResponse
        {
            Id = g.Id,
            Name = g.Name,
            TargetAmount = g.TargetAmount,
            SavedAmount = g.SavedAmount,
            Deadline = g.Deadline,
            IsCompleted = g.IsCompleted,
            ProgressPercent = g.ProgressPercent
        }).ToList();
    }

    public async Task<int> CreateAsync(int userId, SavingsGoalRequest request)
        => await _repo.InsertAsync(new SavingsGoal
        {
            UserId = userId,
            Name = request.Name,
            TargetAmount = request.TargetAmount,
            Deadline = request.Deadline
        });

    public async Task AddFundsAsync(int goalId, int userId, decimal amount)
        => await _repo.AddFundsAsync(goalId, userId, amount);

    public async Task DeleteAsync(int goalId, int userId)
        => await _repo.DeleteAsync(goalId, userId);
}