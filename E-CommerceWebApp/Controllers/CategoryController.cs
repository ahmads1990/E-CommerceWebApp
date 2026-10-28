using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace E_CommerceWebApp.Controllers
{
    [Authorize(Policy = CustomPolicies.canAccessAdmin)]
    public class CategoryController : Controller
    {
        private readonly ICategoryRepo _categoryRepo;
        private readonly IProductRepo _productRepo;
        private readonly IStringLocalizer<SharedResource> _localizer;
        public CategoryController(ICategoryRepo categoryRepo, IProductRepo productRepo, IStringLocalizer<SharedResource> localizer)
        {
            _categoryRepo = categoryRepo;
            _productRepo = productRepo;
            _localizer = localizer;
        }
        // GET: CategoryController
        public async Task<ActionResult> Index()
        {
            var data = await _categoryRepo.GetAllCategoriesAsync();
            ViewData["ProductCounts"] = await _productRepo.GetProductCountPerCategoryAsync();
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
            await ValidateAsync(category);
            if (!ModelState.IsValid)
                return View("Form", category);

            category.CategoryName = category.CategoryName.Trim();
            await _categoryRepo.AddNewCategoryAsync(category);
            TempData["Notice"] = _localizer["“{0}” was added.", category.CategoryName].Value;
            return RedirectToAction(nameof(Index));
        }

        // GET: CategoryController/Update/5
        public async Task<ActionResult> Update(int id)
        {
            var category = await _categoryRepo.GetCategoryWithIDAsync(id);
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
            var category = await _categoryRepo.GetCategoryWithIDAsync(id);
            if (category == null)
                return NotFound();

            form.CategoryID = id;
            await ValidateAsync(form);
            if (!ModelState.IsValid)
                return View("Form", form);

            // change the tracked entity instead of attaching the posted one
            category.CategoryName = form.CategoryName.Trim();
            category.Color = form.Color;
            await _categoryRepo.UpdateCategoryAsync(category);
            TempData["Notice"] = _localizer["“{0}” was saved.", category.CategoryName].Value;
            return RedirectToAction(nameof(Index));
        }

        // POST: CategoryController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id)
        {
            var category = await _categoryRepo.GetCategoryWithIDAsync(id);
            if (category == null)
                return NotFound();

            // deleting a category cascades to its products, so only empty categories can go
            var counts = await _productRepo.GetProductCountPerCategoryAsync();
            if (counts.GetValueOrDefault(id) > 0)
            {
                TempData["Error"] = _localizer["“{0}” still has products. Move or delete them first.", category.CategoryName].Value;
                return RedirectToAction(nameof(Index));
            }

            await _categoryRepo.DeleteCategoryAsync(id);
            TempData["Notice"] = _localizer["“{0}” was deleted.", category.CategoryName].Value;
            return RedirectToAction(nameof(Index));
        }

        private async Task ValidateAsync(Category category)
        {
            ModelState.Remove(nameof(Category.Products));
            if (!Category.Colors.Contains(category.Color))
                ModelState.AddModelError(nameof(Category.Color), _localizer["Choose a colour."]);
            if (string.IsNullOrWhiteSpace(category.CategoryName))
            {
                ModelState.AddModelError(nameof(Category.CategoryName), _localizer["The {0} field is required.", _localizer["Name"]]);
                return;
            }
            var existing = await _categoryRepo.GetCategoryWithNameAsync(category.CategoryName.Trim());
            if (existing != null && existing.CategoryID != category.CategoryID)
                ModelState.AddModelError(nameof(Category.CategoryName), _localizer["An aisle with this name already exists."]);
        }
    }
}
