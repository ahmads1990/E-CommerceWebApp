using E_CommerceWebApp.Services;
using E_CommerceWebApp.Services.Interfaces;
using E_CommerceWebApp.Services.Repositories.Interfaces;
using E_CommerceWebApp.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace E_CommerceWebApp.Controllers
{
    // storefront actions are anonymous; everything else is store admin only
    [Authorize(Policy = CustomPolicies.canAccessAdmin)]
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly ILookupRepo _lookupRepo;
        private readonly ImageService _imageService;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private const int relatedCount = 10;
        private const int adminPageSize = 20;

        public ProductsController(
            IProductService productService,
            ILookupRepo lookupRepo,
            ImageService imageService,
            IStringLocalizer<SharedResource> localizer)
        {
            _productService = productService;
            _lookupRepo = lookupRepo;
            _imageService = imageService;
            _localizer = localizer;
        }

        // GET: Products/ (admin list)
        public async Task<IActionResult> Index(string? searchQuery, int pageNumber = 1)
        {
            var model = await _productService.GetAdminProductsPageAsync(searchQuery, pageNumber, adminPageSize);
            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        // GET: Products/DisplayProducts
        public async Task<IActionResult> DisplayProducts(string? searchQuery, int? categoryId, int? prefectureId, int? dietId, string? sortBy, int pageNumber = 1, int pageSize = 20)
        {
            var filter = new ProductFilter
            {
                SearchQuery = searchQuery,
                CategoryId = categoryId,
                PrefectureId = prefectureId,
                DietId = dietId,
                SortBy = sortBy
            };

            var model = await _productService.GetCatalogPageAsync(filter, pageNumber, pageSize);
            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        [ResponseCache(Duration = 86400, Location = ResponseCacheLocation.Any)]
        // GET: Products/Image/5
        public async Task<IActionResult> Image(int id)
        {
            var imageData = await _productService.GetProductImageAsync(id);
            if (imageData == null)
                return NotFound();

            return File(imageData, "image/jpeg");
        }

        [HttpGet]
        [AllowAnonymous]
        [ResponseCache(Duration = 86400, Location = ResponseCacheLocation.Any)]
        // GET: Products/GalleryImage/5
        public async Task<IActionResult> GalleryImage(int id)
        {
            var imageData = await _productService.GetGalleryImageAsync(id);
            if (imageData == null)
                return NotFound();

            return File(imageData, "image/jpeg");
        }

        // GET: Products/Create
        public async Task<IActionResult> Create()
        {
            var form = await _productService.PrepareCreateFormAsync();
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
                await _productService.FillFormOptionsAsync(form);
                return View("Form", form);
            }

            var product = await _productService.CreateProductAsync(form);
            TempData["Notice"] = _localizer["“{0}” was added.", product.ProductName].Value;
            return RedirectToAction(nameof(Index));
        }

        // GET: Products/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int productID)
        {
            var viewModel = await _productService.GetProductDetailsAsync(productID, relatedCount);
            if (viewModel == null)
                return NotFound();

            return View(viewModel);
        }

        // GET: Products/Update/5
        [HttpGet]
        public async Task<IActionResult> Update(int productID)
        {
            var form = await _productService.PrepareUpdateFormAsync(productID);
            if (form == null)
                return NotFound();

            return View("Form", form);
        }

        // POST: Products/Update/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int productID, ProductFormViewModel form)
        {
            ValidatePhoto(form);
            await ValidatePrefectureAsync(form);
            if (!ModelState.IsValid)
            {
                form.ProductID = productID;
                await _productService.FillFormOptionsAsync(form);
                return View("Form", form);
            }

            var product = await _productService.UpdateProductAsync(productID, form);
            if (product == null)
                return NotFound();

            TempData["Notice"] = _localizer["“{0}” was saved.", product.ProductName].Value;
            return RedirectToAction(nameof(Index));
        }

        // POST: Products/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int productID)
        {
            bool deleted = await _productService.DeleteProductAsync(productID);
            if (!deleted)
                return NotFound();

            TempData["Notice"] = _localizer["Product was deleted."].Value;
            return RedirectToAction(nameof(Index));
        }

        private void ValidatePhoto(ProductFormViewModel form)
        {
            if (form.Photo != null && !_imageService.CheckImage(form.Photo))
            {
                ModelState.AddModelError(nameof(form.Photo),
                    _localizer["Use a PNG or JPG image up to {0} MB.", ImageService.ImageMaxSizeMB]);
            }

            if (form.GalleryPhotos != null && form.GalleryPhotos.Any(p => p != null && !_imageService.CheckImage(p)))
            {
                ModelState.AddModelError(nameof(form.GalleryPhotos),
                    _localizer["Use a PNG or JPG image up to {0} MB.", ImageService.ImageMaxSizeMB]);
            }
        }

        private async Task ValidatePrefectureAsync(ProductFormViewModel form)
        {
            if (form.PrefectureId != null && await _lookupRepo.GetPrefectureAsync(form.PrefectureId.Value) == null)
                ModelState.AddModelError(nameof(form.PrefectureId), _localizer["Choose a prefecture from the list."]);
        }
    }
}
