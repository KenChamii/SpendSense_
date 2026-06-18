using SpendSense.App.Models;

namespace SpendSense.App.Interfaces;

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync();
}