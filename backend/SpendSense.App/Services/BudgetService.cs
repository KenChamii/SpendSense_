using SpendSense.App.DTOs.Budget;
using SpendSense.App.Interfaces;
using SpendSense.App.Models;

namespace SpendSense.App.Services;

public class BudgetService : IBudgetService
{
    private readonly IBudgetRepository _repo;
    public BudgetService(IBudgetRepository repo) => _repo = repo;

    public async Task<List<Budget>> GetWithSpendingAsync(int userId, int month, int year)
        => await _repo.GetWithSpendingAsync(userId, month, year);

    public async Task SetAsync(int userId, BudgetRequest request)
        => await _repo.UpsertAsync(userId, request.CategoryId, request.Amount, request.Month, request.Year);

    public async Task DeleteAsync(int id, int userId)
        => await _repo.DeleteAsync(id, userId);
}