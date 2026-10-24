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
        private const int productsPerAisle = 10;
        private const int prefectureCount = 12;

        public HomeController(IProductRepo productRepo, ICategoryRepo categoryRepo)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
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

            // the big compartment: first snack on the shelves with a photo and a known prefecture
            viewModel.Featured = viewModel.Aisles
                .SelectMany(a => a.Products)
                .FirstOrDefault(p => p.ProductImageID != null && ProductDetails.KanjiFor(ProductDetails.Parse(p.Details).Origin) != null);

            var details = (await _productRepo.GetAllDetailsAsync()).Select(ProductDetails.Parse).ToList();
            viewModel.Prefectures = details
                .Where(d => ProductDetails.KanjiFor(d.Origin) != null)
                .GroupBy(d => d.Origin!)
                .Select(g => new TagCount(g.Key, g.Count()))
                .OrderByDescending(t => t.Count).ThenBy(t => t.Name)
                .Take(prefectureCount)
                .ToList();
            viewModel.Diets = ProductDetails.DietLabels
                .Select(label => new TagCount(label, details.Count(d => d.Diets.Contains(label))))
                .Where(t => t.Count > 0)
                .ToList();

            // every compartment holds something: a photo for the diet cells and the prefecture cell
            var coverTags = viewModel.Diets.Select(d => d.Name).ToList();
            if (viewModel.Prefectures.Count > 0)
                coverTags.Add(viewModel.Prefectures[0].Name);
            var used = new HashSet<int> { viewModel.Featured?.ProductID ?? 0 };
            foreach (var tag in coverTags)
            {
                var cover = (await _productRepo.GetFilteredProductsAsync(new ProductFilter { Tag = tag }, 1, 12))
                    .FirstOrDefault(p => p.ProductImageID != null && !used.Contains(p.ProductID));
                if (cover == null) continue;
                used.Add(cover.ProductID);
                viewModel.Covers[tag == viewModel.Prefectures.FirstOrDefault()?.Name ? "prefecture" : tag] = cover.ProductID;
            }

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
