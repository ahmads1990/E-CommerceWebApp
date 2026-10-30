namespace E_CommerceWebApp.Services.Repositories.Interfaces
{
    public interface IProductRepo
    {
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<IEnumerable<Product>> GetProductsWithPaginationAsync(string searchQuery, int pageNumber, int pageSize);
        Task<int> GetProductCountAsync();
        Task<IEnumerable<Product>> GetFilteredProductsAsync(ProductFilter filter, int pageNumber, int pageSize);
        Task<int> GetFilteredProductCountAsync(ProductFilter filter);
        Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId, int take);
        Task<Dictionary<int, int>> GetProductCountPerCategoryAsync();
        Task<byte[]?> GetProductImageDataAsync(int productID);
        Task<List<int>> GetProductGalleryImageIdsAsync(int productID);
        Task<byte[]?> GetGalleryImageDataAsync(int imageID);
        Task<bool> DeleteGalleryImageAsync(int productID, int imageID);
        Task<Product> GetProductByIDAsync(int productID);
        Task AddNewProductAsync(Product product);
        Task UpdateProductAsync(Product product);
        Task DeleteProductAsync(int productID);
    }
}
