using SpendSense.App.DTOs.Budget;
using SpendSense.App.Models;

namespace SpendSense.App.Interfaces;

public interface IBudgetService
{
    Task<List<Budget>> GetWithSpendingAsync(int userId, int month, int year);
    Task SetAsync(int userId, BudgetRequest request);
    Task DeleteAsync(int id, int userId);
}