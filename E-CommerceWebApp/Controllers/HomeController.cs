using E_CommerceWebApp.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Localization;
using System.Diagnostics;

namespace E_CommerceWebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductRepo _productRepo;
        private readonly ICategoryRepo _categoryRepo;
        private readonly ILookupRepo _lookupRepo;
        private const int productsPerAisle = 10;
        private const int prefectureCount = 12;

        public HomeController(IProductRepo productRepo, ICategoryRepo categoryRepo, ILookupRepo lookupRepo)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
            _lookupRepo = lookupRepo;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepo.GetAllCategoriesAsync();
            var countPerCategory = await _productRepo.GetProductCountPerCategoryAsync();

            var viewModel = new HomeViewModel
            {
                TotalProducts = countPerCategory.Values.Sum()
            };

            // one aisle per category, biggest first
            foreach (var category in categories.OrderByDescending(c => countPerCategory.GetValueOrDefault(c.CategoryID)))
            {
                viewModel.Aisles.Add(new AisleViewModel
                {
                    Category = category,
                    ProductCount = countPerCategory.GetValueOrDefault(category.CategoryID),
                    Products = await _productRepo.GetProductsByCategoryAsync(category.CategoryID, productsPerAisle)
                });
            }

            // the big compartment: first snack on the shelves with a photo and a prefecture
            viewModel.Featured = viewModel.Aisles
                .SelectMany(a => a.Products)
                .FirstOrDefault(p => p.ProductImageID != null && p.Prefecture != null);

            viewModel.Prefectures = (await _lookupRepo.GetTopPrefecturesAsync(prefectureCount)).ToList();
            viewModel.Diets = (await _lookupRepo.GetDietsInUseAsync()).ToList();

            // every compartment holds something: a photo for each diet cell and the prefecture cell
            var used = new HashSet<int> { viewModel.Featured?.ProductID ?? 0 };
            async Task<int?> CoverAsync(ProductFilter filter)
            {
                var cover = (await _productRepo.GetFilteredProductsAsync(filter, 1, 12))
                    .FirstOrDefault(p => p.ProductImageID != null && !used.Contains(p.ProductID));
                if (cover != null)
                    used.Add(cover.ProductID);
                return cover?.ProductID;
            }
            foreach (var diet in viewModel.Diets)
            {
                if (await CoverAsync(new ProductFilter { DietId = diet.DietID }) is int dietCover)
                    viewModel.DietCovers[diet.DietID] = dietCover;
            }
            if (viewModel.Prefectures.Count > 0)
                viewModel.PrefectureCover = await CoverAsync(new ProductFilter { PrefectureId = viewModel.Prefectures[0].PrefectureID });

            return View(viewModel);
        }

        // POST: Home/SetLanguage — stores the chosen UI culture in the localization cookie
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SetLanguage(string culture, string? returnUrl)
        {
            if (SupportedCultures.IsSupported(culture))
            {
                Response.Cookies.Append(
                    CookieRequestCultureProvider.DefaultCookieName,
                    CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                    new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1), IsEssential = true, SameSite = SameSiteMode.Lax });
            }
            return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl! : "~/");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // re-executed by UseStatusCodePagesWithReExecute for 404, 403, ...
        [Route("Home/Status/{code:int}")]
        public IActionResult Status(int code)
        {
            Response.StatusCode = code;
            return View(code);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
