using E_CommerceWebApp.Models;
using E_CommerceWebApp.Services.Interfaces;
using E_CommerceWebApp.Services.Repositories.Interfaces;
using E_CommerceWebApp.ViewModel;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;

namespace E_CommerceWebApp.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepo _productRepo;
        private readonly ICategoryRepo _categoryRepo;
        private readonly ILookupRepo _lookupRepo;
        private readonly ImageService _imageService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public ProductService(
            IProductRepo productRepo,
            ICategoryRepo categoryRepo,
            ILookupRepo lookupRepo,
            ImageService imageService,
            IStringLocalizer<SharedResource> localizer)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
            _lookupRepo = lookupRepo;
            _imageService = imageService;
            _localizer = localizer;
        }

        public async Task<PagedViewModel<IEnumerable<Product>>> GetCatalogPageAsync(ProductFilter filter, int pageNumber, int pageSize)
        {
            int totalRecords = await _productRepo.GetFilteredProductCountAsync(filter);
            var (safePage, _) = PaginationHelper.CalculatePaging(pageNumber, totalRecords, pageSize);
            var products = await _productRepo.GetFilteredProductsAsync(filter, safePage, pageSize);

            return new PagedViewModel<IEnumerable<Product>>(products, safePage, pageSize, totalRecords, filter.SearchQuery)
            {
                Filter = filter
            };
        }

        public async Task<PagedViewModel<IEnumerable<Product>>> GetAdminProductsPageAsync(string? searchQuery, int pageNumber, int pageSize)
        {
            var filter = new ProductFilter { SearchQuery = searchQuery };
            int totalRecords = await _productRepo.GetFilteredProductCountAsync(filter);
            var (safePage, _) = PaginationHelper.CalculatePaging(pageNumber, totalRecords, pageSize);
            var products = await _productRepo.GetFilteredProductsAsync(filter, safePage, pageSize);

            return new PagedViewModel<IEnumerable<Product>>(products, safePage, pageSize, totalRecords, searchQuery)
            {
                Filter = filter
            };
        }

        public async Task<ProductDetailsViewModel?> GetProductDetailsAsync(int productId, int relatedCount = 10)
        {
            var product = await _productRepo.GetProductByIDAsync(productId);
            if (product == null)
                return null;

            var galleryIds = await _productRepo.GetProductGalleryImageIdsAsync(productId);

            var viewModel = new ProductDetailsViewModel
            {
                Product = product,
                GalleryImageIds = galleryIds,
                SameCategory = (await _productRepo.GetFilteredProductsAsync(
                        new ProductFilter { CategoryId = product.CategoryId }, 1, relatedCount + 1))
                    .Where(p => p.ProductID != product.ProductID).Take(relatedCount)
            };

            if (product.PrefectureId != null)
            {
                viewModel.SameOrigin = (await _productRepo.GetFilteredProductsAsync(
                        new ProductFilter { PrefectureId = product.PrefectureId }, 1, relatedCount + 1))
                    .Where(p => p.ProductID != product.ProductID).Take(relatedCount);
            }

            return viewModel;
        }

        public async Task<ProductFormViewModel> PrepareCreateFormAsync()
        {
            var form = new ProductFormViewModel();
            await FillFormOptionsAsync(form);
            return form;
        }

        public async Task<ProductFormViewModel?> PrepareUpdateFormAsync(int productId)
        {
            var product = await _productRepo.GetProductByIDAsync(productId);
            if (product == null)
                return null;

            var form = ProductFormViewModel.From(product);
            form.ExistingGalleryImageIds = await _productRepo.GetProductGalleryImageIdsAsync(productId);
            await FillFormOptionsAsync(form);
            return form;
        }

        public async Task<Product> CreateProductAsync(ProductFormViewModel form)
        {
            var product = new Product();
            form.ApplyTo(product, await _lookupRepo.GetDietsAsync(), await _lookupRepo.GetAllergensAsync());

            if (form.Photo != null && _imageService.CheckImage(form.Photo))
            {
                product.ProductImage = ProductFormViewModel.ToImage(form.Photo);
            }

            if (form.GalleryPhotos != null)
            {
                int order = 0;
                foreach (var photo in form.GalleryPhotos.Where(p => p != null && _imageService.CheckImage(p)))
                {
                    product.Images.Add(ProductFormViewModel.ToImage(photo, order++));
                }
            }

            await _productRepo.AddNewProductAsync(product);
            return product;
        }

        public async Task<Product?> UpdateProductAsync(int productId, ProductFormViewModel form)
        {
            var product = await _productRepo.GetProductByIDAsync(productId);
            if (product == null)
                return null;

            form.ApplyTo(product, await _lookupRepo.GetDietsAsync(), await _lookupRepo.GetAllergensAsync());

            if (form.Photo != null && _imageService.CheckImage(form.Photo))
            {
                product.ProductImage = ProductFormViewModel.ToImage(form.Photo);
            }

            if (form.RemoveGalleryImageIds != null)
            {
                foreach (int imageId in form.RemoveGalleryImageIds)
                {
                    await _productRepo.DeleteGalleryImageAsync(productId, imageId);
                }
            }

            if (form.GalleryPhotos != null)
            {
                var existingIds = await _productRepo.GetProductGalleryImageIdsAsync(productId);
                int order = existingIds.Count;
                foreach (var photo in form.GalleryPhotos.Where(p => p != null && _imageService.CheckImage(p)))
                {
                    product.Images.Add(ProductFormViewModel.ToImage(photo, order++));
                }
            }

            await _productRepo.UpdateProductAsync(product);
            return product;
        }

        public async Task<bool> DeleteProductAsync(int productId)
        {
            var product = await _productRepo.GetProductByIDAsync(productId);
            if (product == null)
                return false;

            await _productRepo.DeleteProductAsync(productId);
            return true;
        }

        public async Task<byte[]?> GetProductImageAsync(int productId)
        {
            return await _productRepo.GetProductImageDataAsync(productId);
        }

        public async Task<byte[]?> GetGalleryImageAsync(int imageId)
        {
            return await _productRepo.GetGalleryImageDataAsync(imageId);
        }

        public async Task FillFormOptionsAsync(ProductFormViewModel form)
        {
            if (form.ProductID != null && form.ExistingGalleryImageIds.Count == 0)
            {
                form.ExistingGalleryImageIds = await _productRepo.GetProductGalleryImageIdsAsync(form.ProductID.Value);
            }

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
