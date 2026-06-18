using Npgsql;
using SpendSense.App.Interfaces;
using SpendSense.App.Models;
using Microsoft.Extensions.Configuration;

namespace SpendSense.App.Repositories;

public class UserRepository : IUserRepository
{
    private readonly string _conn;

    public UserRepository(IConfiguration config)
    {
        _conn = config.GetConnectionString("DefaultConnection")!;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        await using var conn = new NpgsqlConnection(_conn);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("SELECT * FROM sp_get_user_by_email(@email)", conn);
        cmd.Parameters.AddWithValue("email", email);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;

        return new User
        {
            Id = reader.GetInt32(0),
            Email = reader.GetString(1),
            Name = reader.GetString(2),
            Password = reader.GetString(3)
        };
    }

    public async Task<User> CreateAsync(User user)
    {
        await using var conn = new NpgsqlConnection(_conn);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand("SELECT sp_create_user(@email, @name, @pwd)", conn);
        cmd.Parameters.AddWithValue("email", user.Email);
        cmd.Parameters.AddWithValue("name", user.Name);
        cmd.Parameters.AddWithValue("pwd", user.Password);

        user.Id = Convert.ToInt32(await cmd.ExecuteScalarAsync());
        return user;
    }
}