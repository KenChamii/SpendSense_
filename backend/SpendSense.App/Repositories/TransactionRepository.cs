using Npgsql;
using SpendSense.App.Interfaces;
using SpendSense.App.Models;
using Microsoft.Extensions.Configuration;

namespace SpendSense.App.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly string _conn;

    public TransactionRepository(IConfiguration config)
    {
        _conn = config.GetConnectionString("DefaultConnection")!;
    }

    private static Transaction Read(NpgsqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        CategoryId = reader.GetInt32(1),
        CategoryName = reader.GetString(2),
        CategoryIcon = reader.GetString(3),
        CategoryColor = reader.GetString(4),
        Amount = reader.GetDecimal(5),
        Type = reader.GetString(6),
        Description = reader.IsDBNull(7) ? null : reader.GetString(7),
        TransactionDate = reader.GetFieldValue<DateOnly>(8),
        IsRecurring = reader.GetBoolean(9)
    };

    public async Task<List<Transaction>> GetByMonthAsync(int userId, int month, int year)
    {
        var list = new List<Transaction>();
        await using var conn = new NpgsqlConnection(_conn);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("SELECT * FROM sp_get_transactions(@uid, @month, @year)", conn);
        cmd.Parameters.AddWithValue("uid", userId);
        cmd.Parameters.AddWithValue("month", month);
        cmd.Parameters.AddWithValue("year", year);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) list.Add(Read(reader));
        return list;
    }

    public async Task<List<Transaction>> GetAllAsync(int userId)
    {
        var list = new List<Transaction>();
        await using var conn = new NpgsqlConnection(_conn);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("SELECT * FROM sp_get_all_transactions(@uid)", conn);
        cmd.Parameters.AddWithValue("uid", userId);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) list.Add(Read(reader));
        return list;
    }

    public async Task<int> InsertAsync(Transaction t)
    {
        await using var conn = new NpgsqlConnection(_conn);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "SELECT sp_insert_transaction(@uid,@cat,@amt,@type,@desc,@date,@recur)", conn);
        cmd.Parameters.AddWithValue("uid", t.UserId);
        cmd.Parameters.AddWithValue("cat", t.CategoryId);
        cmd.Parameters.AddWithValue("amt", t.Amount);
        cmd.Parameters.AddWithValue("type", t.Type);
        cmd.Parameters.AddWithValue("desc", (object?)t.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("date", t.TransactionDate);
        cmd.Parameters.AddWithValue("recur", t.IsRecurring);

        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task DeleteAsync(int id, int userId)
    {
        await using var conn = new NpgsqlConnection(_conn);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("SELECT sp_delete_transaction(@id, @uid)", conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.Parameters.AddWithValue("uid", userId);
        await cmd.ExecuteNonQueryAsync();
    }
}