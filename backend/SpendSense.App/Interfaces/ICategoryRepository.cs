namespace SpendSense.App.Interfaces;

public interface ICategoryRepository
{
    Task<List<Models.Category>> GetAllAsync();
}