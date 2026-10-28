using E_CommerceWebApp.Models;

namespace E_CommerceWebApp.Services.Interfaces
{
    public record CategoryOperationResult(bool Success, string? ErrorMessage = null, Category? Category = null);

    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllCategoriesAsync();
        Task<Dictionary<int, int>> GetProductCountPerCategoryAsync();
        Task<Category?> GetCategoryByIdAsync(int id);
        Task<CategoryOperationResult> CreateCategoryAsync(Category category);
        Task<CategoryOperationResult> UpdateCategoryAsync(int id, Category category);
        Task<CategoryOperationResult> DeleteCategoryAsync(int id);
    }
}
