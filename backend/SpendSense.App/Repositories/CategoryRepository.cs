using Npgsql;
using SpendSense.App.Interfaces;
using SpendSense.App.Models;
using Microsoft.Extensions.Configuration;

namespace SpendSense.App.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly string _conn;

    public CategoryRepository(IConfiguration config)
    {
        _conn = config.GetConnectionString("DefaultConnection")!;
    }

    public async Task<List<Category>> GetAllAsync()
    {
        var list = new List<Category>();
        await using var conn = new NpgsqlConnection(_conn);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("SELECT * FROM sp_get_categories()", conn);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new Category
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Icon = reader.GetString(2),
                Color = reader.GetString(3)
            });
        }
        return list;
    }
}