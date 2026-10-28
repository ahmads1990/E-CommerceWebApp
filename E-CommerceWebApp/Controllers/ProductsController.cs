using E_CommerceWebApp.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;

namespace E_CommerceWebApp.Controllers
{
    // storefront actions are anonymous; everything else is store admin only
    [Authorize(Policy = CustomPolicies.canAccessAdmin)]
    public class ProductsController : Controller
    {
        private readonly IProductRepo _productRepo;
        private readonly ICategoryRepo _categoryRepo;
        private readonly ILookupRepo _lookupRepo;
        private readonly ImageService _imageService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private const int relatedCount = 10;
        private const int adminPageSize = 20;
        public ProductsController(IProductRepo productRepo, ImageService imageService, ICategoryRepo categoryRepo, ILookupRepo lookupRepo, IStringLocalizer<SharedResource> localizer)
        {
            _productRepo = productRepo;
            _imageService = imageService;
            _categoryRepo = categoryRepo;
            _lookupRepo = lookupRepo;
            _localizer = localizer;
        }

        // GET: Products/ (admin list)
        public async Task<IActionResult> Index(string? searchQuery, int pageNumber = 1)
        {
            var filter = new ProductFilter { SearchQuery = searchQuery };
            int totalRecords = await _productRepo.GetFilteredProductCountAsync(filter);
            int lastPage = Math.Max(1, (int)Math.Ceiling((double)totalRecords / adminPageSize));
            pageNumber = Math.Clamp(pageNumber, 1, lastPage);

            var products = await _productRepo.GetFilteredProductsAsync(filter, pageNumber, adminPageSize);

            return View(new PagedViewModel<IEnumerable<Product>>
                            (products, pageNumber, adminPageSize, totalRecords, searchQuery) { Filter = filter });
        }
        [HttpGet]
        [AllowAnonymous]
        // GET: Products/DisplayProducts (pageNumber, pageSize)
        // this function is mainly for normal users
        public async Task<IActionResult> DisplayProducts(string? searchQuery, int? categoryId, int? prefectureId, int? dietId, int pageNumber = 1, int pageSize = 20)
        {
            var filter = new ProductFilter { SearchQuery = searchQuery, CategoryId = categoryId, PrefectureId = prefectureId, DietId = dietId };
            int totalRecords = await _productRepo.GetFilteredProductCountAsync(filter);
            int lastPage = Math.Max(1, (int)Math.Ceiling((double)totalRecords / pageSize));

            // checking
            pageNumber = Math.Clamp(pageNumber, 1, lastPage);

            var products = await _productRepo.GetFilteredProductsAsync(filter, pageNumber, pageSize);

            return View(new PagedViewModel<IEnumerable<Product>>
                            (products, pageNumber, pageSize, totalRecords, searchQuery) { Filter = filter });
        }
        [HttpGet]
        [AllowAnonymous]
        [ResponseCache(Duration = 86400, Location = ResponseCacheLocation.Any)]
        // GET: Products/Image/5
        public async Task<IActionResult> Image(int id)
        {
            var imageData = await _productRepo.GetProductImageDataAsync(id);
            if (imageData == null)
                return NotFound();

            return File(imageData, "image/jpeg");
        }
        // GET: Products/Create
        public async Task<IActionResult> Create()
        {
            var form = new ProductFormViewModel();
            await FillOptionsAsync(form);
            return View("Form", form);
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductFormViewModel form)
        {
            ValidatePhoto(form);
            await ValidatePrefectureAsync(form);
            if (!ModelState.IsValid)
            {
                await FillOptionsAsync(form);
                return View("Form", form);
            }

            var product = new Product();
            form.ApplyTo(product, await _lookupRepo.GetDietsAsync(), await _lookupRepo.GetAllergensAsync());
            if (form.Photo != null)
                product.ProductImage = ProductFormViewModel.ToImage(form.Photo);

            await _productRepo.AddNewProductAsync(product);
            TempData["Notice"] = _localizer["“{0}” was added.", product.ProductName].Value;
            return RedirectToAction(nameof(Index));
        }
        // GET: Products/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int productID)
        {
            var product = await _productRepo.GetProductByIDAsync(productID);
            if (product == null)
                return NotFound();

            var viewModel = new ProductDetailsViewModel
            {
                Product = product,
                SameCategory = (await _productRepo.GetFilteredProductsAsync(
                        new ProductFilter { CategoryId = product.CategoryId }, 1, relatedCount + 1))
                    .Where(p => p.ProductID != product.ProductID).Take(relatedCount),
            };
            if (product.PrefectureId != null)
            {
                viewModel.SameOrigin = (await _productRepo.GetFilteredProductsAsync(
                        new ProductFilter { PrefectureId = product.PrefectureId }, 1, relatedCount + 1))
                    .Where(p => p.ProductID != product.ProductID).Take(relatedCount);
            }
            return View(viewModel);
        }
        // GET: Products/Update/5
        [HttpGet]
        public async Task<IActionResult> Update(int productID)
        {
            var product = await _productRepo.GetProductByIDAsync(productID);
            if (product == null)
            {
                return NotFound();
            }
            var form = ProductFormViewModel.From(product);
            await FillOptionsAsync(form);
            return View("Form", form);
        }
        // POST: Products/Update/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int productID, ProductFormViewModel form)
        {
            var product = await _productRepo.GetProductByIDAsync(productID);
            if (product == null)
                return NotFound();

            ValidatePhoto(form);
            await ValidatePrefectureAsync(form);
            if (!ModelState.IsValid)
            {
                form.ProductID = productID;
                form.HasPhoto = product.ProductImageID != null;
                await FillOptionsAsync(form);
                return View("Form", form);
            }

            form.ApplyTo(product, await _lookupRepo.GetDietsAsync(), await _lookupRepo.GetAllergensAsync());
            if (form.Photo != null)
                product.ProductImage = ProductFormViewModel.ToImage(form.Photo);

            await _productRepo.UpdateProductAsync(product);
            TempData["Notice"] = _localizer["“{0}” was saved.", product.ProductName].Value;
            return RedirectToAction(nameof(Index));
        }
        // POST: Products/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int productID)
        {
            var product = await _productRepo.GetProductByIDAsync(productID);
            if (product == null)
                return NotFound();

            await _productRepo.DeleteProductAsync(productID);
            TempData["Notice"] = _localizer["“{0}” was deleted.", product.ProductName].Value;
            return RedirectToAction(nameof(Index));
        }

        private void ValidatePhoto(ProductFormViewModel form)
        {
            // the photo is optional, but when one is sent it must be a small png/jpg
            if (form.Photo != null && !_imageService.CheckImage(form.Photo))
            {
                ModelState.AddModelError(nameof(form.Photo),
                    _localizer["Use a PNG or JPG image up to {0} MB.", ImageService.ImageMaxSizeMB]);
            }
        }

        private async Task ValidatePrefectureAsync(ProductFormViewModel form)
        {
            if (form.PrefectureId != null && await _lookupRepo.GetPrefectureAsync(form.PrefectureId.Value) == null)
                ModelState.AddModelError(nameof(form.PrefectureId), _localizer["Choose a prefecture from the list."]);
        }

        private async Task FillOptionsAsync(ProductFormViewModel form)
        {
            var categories = await _categoryRepo.GetAllCategoriesAsync();
            form.Categories = categories
                .Select(c => new SelectListItem(_localizer[c.CategoryName], c.CategoryID.ToString()))
                .ToList();
            form.Prefectures = (await _lookupRepo.GetPrefecturesAsync())
                .Select(p => new SelectListItem($"{_localizer[p.Name]} · {p.Kanji}", p.PrefectureID.ToString()))
                .ToList();
            form.Diets = (await _lookupRepo.GetDietsAsync())
                .Select(d => new SelectListItem(_localizer[d.Name], d.DietID.ToString(), form.DietIds.Contains(d.DietID)))
                .ToList();
            form.Allergens = (await _lookupRepo.GetAllergensAsync())
                .Select(a => new SelectListItem(_localizer[a.Name], a.AllergenID.ToString(), form.AllergenIds.Contains(a.AllergenID)))
                .ToList();
        }
    }
}
