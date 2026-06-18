using Npgsql;
using SpendSense.App.Interfaces;
using SpendSense.App.Models;
using Microsoft.Extensions.Configuration;

namespace SpendSense.App.Repositories;

public class SavingsGoalRepository : ISavingsGoalRepository
{
    private readonly string _conn;

    public SavingsGoalRepository(IConfiguration config)
    {
        _conn = config.GetConnectionString("DefaultConnection")!;
    }

    public async Task<List<SavingsGoal>> GetAllAsync(int userId)
    {
        var list = new List<SavingsGoal>();
        await using var conn = new NpgsqlConnection(_conn);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("SELECT * FROM sp_get_savings_goals(@uid)", conn);
        cmd.Parameters.AddWithValue("uid", userId);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new SavingsGoal
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                TargetAmount = reader.GetDecimal(2),
                SavedAmount = reader.GetDecimal(3),
                Deadline = reader.IsDBNull(4) ? null : reader.GetFieldValue<DateOnly>(4),
                IsCompleted = reader.GetBoolean(5)
            });
        }
        return list;
    }

    public async Task<int> InsertAsync(SavingsGoal goal)
    {
        await using var conn = new NpgsqlConnection(_conn);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("SELECT sp_insert_savings_goal(@uid, @name, @target, @deadline)", conn);
        cmd.Parameters.AddWithValue("uid", goal.UserId);
        cmd.Parameters.AddWithValue("name", goal.Name);
        cmd.Parameters.AddWithValue("target", goal.TargetAmount);
        cmd.Parameters.AddWithValue("deadline", (object?)goal.Deadline ?? DBNull.Value);

        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task AddFundsAsync(int id, int userId, decimal amount)
    {
        await using var conn = new NpgsqlConnection(_conn);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("SELECT sp_add_to_savings(@id, @uid, @amt)", conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.Parameters.AddWithValue("uid", userId);
        cmd.Parameters.AddWithValue("amt", amount);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(int id, int userId)
    {
        await using var conn = new NpgsqlConnection(_conn);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("SELECT sp_delete_savings_goal(@id, @uid)", conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.Parameters.AddWithValue("uid", userId);
        await cmd.ExecuteNonQueryAsync();
    }
}