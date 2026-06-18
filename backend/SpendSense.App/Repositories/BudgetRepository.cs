using Npgsql;
using SpendSense.App.Interfaces;
using SpendSense.App.Models;
using Microsoft.Extensions.Configuration;

namespace SpendSense.App.Repositories;

public class BudgetRepository : IBudgetRepository
{
    private readonly string _conn;

    public BudgetRepository(IConfiguration config)
    {
        _conn = config.GetConnectionString("DefaultConnection")!;
    }

    public async Task<List<Budget>> GetWithSpendingAsync(int userId, int month, int year)
    {
        var list = new List<Budget>();
        await using var conn = new NpgsqlConnection(_conn);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("SELECT * FROM sp_get_budgets_with_spending(@uid, @month, @year)", conn);
        cmd.Parameters.AddWithValue("uid", userId);
        cmd.Parameters.AddWithValue("month", month);
        cmd.Parameters.AddWithValue("year", year);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new Budget
            {
                Id = reader.GetInt32(0),
                CategoryId = reader.GetInt32(1),
                CategoryName = reader.GetString(2),
                Amount = reader.GetDecimal(3),
                Spent = reader.GetDecimal(4)
            });
        }
        return list;
    }

    public async Task UpsertAsync(int userId, int categoryId, decimal amount, int month, int year)
    {
        await using var conn = new NpgsqlConnection(_conn);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("SELECT sp_upsert_budget(@uid, @cat, @amt, @month, @year)", conn);
        cmd.Parameters.AddWithValue("uid", userId);
        cmd.Parameters.AddWithValue("cat", categoryId);
        cmd.Parameters.AddWithValue("amt", amount);
        cmd.Parameters.AddWithValue("month", month);
        cmd.Parameters.AddWithValue("year", year);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(int id, int userId)
    {
        await using var conn = new NpgsqlConnection(_conn);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("SELECT sp_delete_budget(@id, @uid)", conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.Parameters.AddWithValue("uid", userId);
        await cmd.ExecuteNonQueryAsync();
    }
}