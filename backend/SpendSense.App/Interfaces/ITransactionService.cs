using SpendSense.App.DTOs.Transaction;

namespace SpendSense.App.Interfaces;

public interface ITransactionService
{
    Task<List<TransactionResponse>> GetMonthlyAsync(int userId, int month, int year);
    Task<List<TransactionResponse>> GetAllAsync(int userId);
    Task<int> AddAsync(int userId, TransactionRequest request);
    Task DeleteAsync(int id, int userId);
}