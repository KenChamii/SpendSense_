namespace SpendSense.App.Interfaces;

public interface IUserRepository
{
    Task<Models.User?> GetByEmailAsync(string email);
    Task<Models.User> CreateAsync(Models.User user);
}