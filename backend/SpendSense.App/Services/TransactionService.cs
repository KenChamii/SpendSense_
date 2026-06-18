using SpendSense.App.DTOs.Transaction;
using SpendSense.App.Interfaces;
using SpendSense.App.Models;

namespace SpendSense.App.Services;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _repo;
    public TransactionService(ITransactionRepository repo) => _repo = repo;

    public async Task<List<TransactionResponse>> GetMonthlyAsync(int userId, int month, int year)
    {
        var items = await _repo.GetByMonthAsync(userId, month, year);
        return items.Select(Map).ToList();
    }

    public async Task<List<TransactionResponse>> GetAllAsync(int userId)
    {
        var items = await _repo.GetAllAsync(userId);
        return items.Select(Map).ToList();
    }

    public async Task<int> AddAsync(int userId, TransactionRequest request)
    {
        return await _repo.InsertAsync(new Transaction
        {
            UserId = userId,
            CategoryId = request.CategoryId,
            Amount = request.Amount,
            Type = request.Type,
            Description = request.Description,
            TransactionDate = request.TransactionDate,
            IsRecurring = request.IsRecurring
        });
    }

    public async Task DeleteAsync(int id, int userId)
        => await _repo.DeleteAsync(id, userId);

    private static TransactionResponse Map(Transaction t) => new()
    {
        Id = t.Id,
        CategoryId = t.CategoryId,
        CategoryName = t.CategoryName,
        CategoryIcon = t.CategoryIcon,
        CategoryColor = t.CategoryColor,
        Amount = t.Amount,
        Type = t.Type,
        Description = t.Description,
        TransactionDate = t.TransactionDate,
        IsRecurring = t.IsRecurring
    };
}