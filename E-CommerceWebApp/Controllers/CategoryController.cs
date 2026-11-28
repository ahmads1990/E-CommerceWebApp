using E_CommerceWebApp.Models;
using E_CommerceWebApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace E_CommerceWebApp.Controllers
{
    [Authorize(Policy = CustomPolicies.canAccessAdmin)]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public CategoryController(ICategoryService categoryService, IStringLocalizer<SharedResource> localizer)
        {
            _categoryService = categoryService;
            _localizer = localizer;
        }

        // GET: CategoryController
        public async Task<ActionResult> Index()
        {
            var data = await _categoryService.GetAllCategoriesAsync();
            ViewData["ProductCounts"] = await _categoryService.GetProductCountPerCategoryAsync();
            return View(data);
        }

        // GET: CategoryController/Create
        public ActionResult Create()
        {
            return View("Form", new Category());
        }

        // POST: CategoryController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Category category)
        {
            ModelState.Remove(nameof(Category.Products));
            if (!ModelState.IsValid)
                return View("Form", category);

            var result = await _categoryService.CreateCategoryAsync(category);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Invalid category data");
                return View("Form", category);
            }

            TempData["Notice"] = _localizer["“{0}” was added.", result.Category!.CategoryName].Value;
            return RedirectToAction(nameof(Index));
        }

        // GET: CategoryController/Update/5
        public async Task<ActionResult> Update(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return View("Form", category);
        }

        // POST: CategoryController/Update/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Update(int id, Category form)
        {
            ModelState.Remove(nameof(Category.Products));
            if (!ModelState.IsValid)
                return View("Form", form);

            var result = await _categoryService.UpdateCategoryAsync(id, form);
            if (!result.Success)
            {
                if (result.ErrorMessage == "Category not found")
                    return NotFound();

                ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Invalid category data");
                return View("Form", form);
            }

            TempData["Notice"] = _localizer["“{0}” was saved.", result.Category!.CategoryName].Value;
            return RedirectToAction(nameof(Index));
        }

        // POST: CategoryController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _categoryService.DeleteCategoryAsync(id);
            if (!result.Success)
            {
                if (result.ErrorMessage == "Category not found")
                    return NotFound();

                TempData["Error"] = result.ErrorMessage;
                return RedirectToAction(nameof(Index));
            }

            TempData["Notice"] = _localizer["“{0}” was deleted.", result.Category!.CategoryName].Value;
            return RedirectToAction(nameof(Index));
        }
    }
}
