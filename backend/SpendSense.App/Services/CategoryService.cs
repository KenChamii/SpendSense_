using SpendSense.App.Interfaces;
using SpendSense.App.Models;

namespace SpendSense.App.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repo;
    public CategoryService(ICategoryRepository repo) => _repo = repo;
    public async Task<List<Category>> GetAllAsync() => await _repo.GetAllAsync();
}