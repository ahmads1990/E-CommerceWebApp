using E_CommerceWebApp.Models;
using E_CommerceWebApp.Services.Interfaces;
using E_CommerceWebApp.Services.Repositories.Interfaces;
using Microsoft.Extensions.Localization;

namespace E_CommerceWebApp.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepo _categoryRepo;
        private readonly IProductRepo _productRepo;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public CategoryService(ICategoryRepo categoryRepo, IProductRepo productRepo, IStringLocalizer<SharedResource> localizer)
        {
            _categoryRepo = categoryRepo;
            _productRepo = productRepo;
            _localizer = localizer;
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await _categoryRepo.GetAllCategoriesAsync();
        }

        public async Task<Dictionary<int, int>> GetProductCountPerCategoryAsync()
        {
            return await _productRepo.GetProductCountPerCategoryAsync();
        }

        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            if (id < 1)
                return null;

            return await _categoryRepo.GetCategoryWithIDAsync(id);
        }

        public async Task<CategoryOperationResult> CreateCategoryAsync(Category category)
        {
            string trimmedName = category.CategoryName?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(trimmedName))
                return new CategoryOperationResult(false, _localizer["The {0} field is required.", _localizer["Name"]].Value);

            if (!Category.Colors.Contains(category.Color))
                return new CategoryOperationResult(false, _localizer["Choose a colour."].Value);

            var existing = await _categoryRepo.GetCategoryWithNameAsync(trimmedName);
            if (existing != null)
                return new CategoryOperationResult(false, _localizer["An aisle with this name already exists."].Value);

            category.CategoryName = trimmedName;
            await _categoryRepo.AddNewCategoryAsync(category);
            return new CategoryOperationResult(true, null, category);
        }

        public async Task<CategoryOperationResult> UpdateCategoryAsync(int id, Category form)
        {
            var category = await _categoryRepo.GetCategoryWithIDAsync(id);
            if (category == null)
                return new CategoryOperationResult(false, "Category not found");

            string trimmedName = form.CategoryName?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(trimmedName))
                return new CategoryOperationResult(false, _localizer["The {0} field is required.", _localizer["Name"]].Value);

            if (!Category.Colors.Contains(form.Color))
                return new CategoryOperationResult(false, _localizer["Choose a colour."].Value);

            var existing = await _categoryRepo.GetCategoryWithNameAsync(trimmedName);
            if (existing != null && existing.CategoryID != id)
                return new CategoryOperationResult(false, _localizer["An aisle with this name already exists."].Value);

            category.CategoryName = trimmedName;
            category.Color = form.Color;
            await _categoryRepo.UpdateCategoryAsync(category);
            return new CategoryOperationResult(true, null, category);
        }

        public async Task<CategoryOperationResult> DeleteCategoryAsync(int id)
        {
            var category = await _categoryRepo.GetCategoryWithIDAsync(id);
            if (category == null)
                return new CategoryOperationResult(false, "Category not found");

            var counts = await _productRepo.GetProductCountPerCategoryAsync();
            if (counts.GetValueOrDefault(id) > 0)
            {
                return new CategoryOperationResult(false, _localizer["“{0}” still has products. Move or delete them first.", category.CategoryName].Value);
            }

            await _categoryRepo.DeleteCategoryAsync(id);
            return new CategoryOperationResult(true, null, category);
        }
    }
}
