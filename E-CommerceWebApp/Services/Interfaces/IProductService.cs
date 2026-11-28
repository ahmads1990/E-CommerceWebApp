using E_CommerceWebApp.Models;
using E_CommerceWebApp.ViewModel;

namespace E_CommerceWebApp.Services.Interfaces
{
    public interface IProductService
    {
        Task<PagedViewModel<IEnumerable<Product>>> GetCatalogPageAsync(ProductFilter filter, int pageNumber, int pageSize);
        Task<PagedViewModel<IEnumerable<Product>>> GetAdminProductsPageAsync(string? searchQuery, int pageNumber, int pageSize);
        Task<ProductDetailsViewModel?> GetProductDetailsAsync(int productId, int relatedCount = 10);
        Task<ProductFormViewModel> PrepareCreateFormAsync();
        Task<ProductFormViewModel?> PrepareUpdateFormAsync(int productId);
        Task<Product> CreateProductAsync(ProductFormViewModel form);
        Task<Product?> UpdateProductAsync(int productId, ProductFormViewModel form);
        Task<bool> DeleteProductAsync(int productId);
        Task<byte[]?> GetProductImageAsync(int productId);
        Task<byte[]?> GetGalleryImageAsync(int imageId);
        Task FillFormOptionsAsync(ProductFormViewModel form);
    }
}
