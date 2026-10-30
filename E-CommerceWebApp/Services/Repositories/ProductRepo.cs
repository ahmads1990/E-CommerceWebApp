using Microsoft.EntityFrameworkCore;

namespace E_CommerceWebApp.Services.Repositories
{
    public class ProductRepo : IProductRepo
    {
        ApplicationDBContext _dbContext;
        public ProductRepo(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _dbContext.Products
                        .Include(p => p.ProductImage)
                        .ToListAsync();
        }
        public async Task<IEnumerable<Product>> GetProductsWithPaginationAsync(string searchQuery, int pageNumber, int pageSize)
        {
            // start the query
            var query = _dbContext.Products.AsQueryable();
            // apply search by name query if existed
            if (!string.IsNullOrEmpty(searchQuery))
            {
                query = query.Where(p => p.ProductName.Contains(searchQuery));
            }
            // paginate and return the result
            int startingIndex = (pageNumber - 1) * pageSize;
            if (startingIndex < 0) return new List<Product>();
            return await query
                        .Include(p => p.ProductImage)
                        .OrderBy(p => p.ProductID)
                        .Skip(startingIndex)
                        .Take(pageSize)
                        .ToListAsync();
        }
        public async Task<int> GetProductCountAsync()
        {
            return await _dbContext.Products.CountAsync();
        }
        public async Task<IEnumerable<Product>> GetFilteredProductsAsync(ProductFilter filter, int pageNumber, int pageSize)
        {
            int startingIndex = (pageNumber - 1) * pageSize;
            if (startingIndex < 0) return new List<Product>();

            // images are served by ProductsController.Image, so they aren't loaded here
            var query = ApplyFilter(filter)
                        .Include(p => p.Category)
                        .Include(p => p.Prefecture)
                        .Include(p => p.Diets)
                        .AsSplitQuery();

            query = filter.SortBy switch
            {
                // Cast to double so SQLite (test provider) and SQL Server (production) both support ORDER BY on decimal
                "price_asc" => query.OrderBy(p => (double)p.Price).ThenBy(p => p.ProductID),
                "price_desc" => query.OrderByDescending(p => (double)p.Price).ThenBy(p => p.ProductID),
                "name_asc" => query.OrderBy(p => p.ProductName).ThenBy(p => p.ProductID),
                "name_desc" => query.OrderByDescending(p => p.ProductName).ThenBy(p => p.ProductID),
                "newest" => query.OrderByDescending(p => p.ProductID),
                _ => query.OrderBy(p => p.ProductID)
            };

            return await query
                        .Skip(startingIndex)
                        .Take(pageSize)
                        .ToListAsync();
        }
        public async Task<int> GetFilteredProductCountAsync(ProductFilter filter)
        {
            return await ApplyFilter(filter).CountAsync();
        }
        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId, int take)
        {
            return await _dbContext.Products
                        .Where(p => p.CategoryId == categoryId)
                        .Include(p => p.Prefecture)
                        .Include(p => p.Diets)
                        .AsSplitQuery()
                        .OrderBy(p => p.ProductID)
                        .Take(take)
                        .ToListAsync();
        }
        public async Task<Dictionary<int, int>> GetProductCountPerCategoryAsync()
        {
            return await _dbContext.Products
                        .GroupBy(p => p.CategoryId)
                        .ToDictionaryAsync(g => g.Key, g => g.Count());
        }
        public async Task<byte[]?> GetProductImageDataAsync(int productID)
        {
            return await _dbContext.Products
                        .Where(p => p.ProductID == productID && p.ProductImage != null)
                        .Select(p => p.ProductImage!.ImageData)
                        .FirstOrDefaultAsync();
        }
        public async Task<List<int>> GetProductGalleryImageIdsAsync(int productID)
        {
            return await _dbContext.ProductImages
                        .Where(pi => pi.ProductID == productID)
                        .OrderBy(pi => pi.SortOrder)
                        .ThenBy(pi => pi.ProductImageID)
                        .Select(pi => pi.ProductImageID)
                        .ToListAsync();
        }
        public async Task<byte[]?> GetGalleryImageDataAsync(int imageID)
        {
            return await _dbContext.ProductImages
                        .Where(pi => pi.ProductImageID == imageID)
                        .Select(pi => pi.ImageData)
                        .FirstOrDefaultAsync();
        }
        public async Task<bool> DeleteGalleryImageAsync(int productID, int imageID)
        {
            var img = await _dbContext.ProductImages
                        .FirstOrDefaultAsync(pi => pi.ProductImageID == imageID && pi.ProductID == productID);
            if (img == null)
                return false;

            _dbContext.ProductImages.Remove(img);
            await _dbContext.SaveChangesAsync();
            return true;
        }
        private IQueryable<Product> ApplyFilter(ProductFilter filter)
        {
            var query = _dbContext.Products.AsQueryable();
            if (!string.IsNullOrEmpty(filter.SearchQuery))
                query = query.Where(p => p.ProductName.Contains(filter.SearchQuery));
            if (filter.CategoryId != null)
                query = query.Where(p => p.CategoryId == filter.CategoryId);
            if (filter.PrefectureId != null)
                query = query.Where(p => p.PrefectureId == filter.PrefectureId);
            if (filter.DietId != null)
                query = query.Where(p => p.Diets.Any(d => d.DietID == filter.DietId));
            return query;
        }
        public async Task<Product> GetProductByIDAsync(int productID)
        {
            return await _dbContext.Products
                    .Include(p => p.Category)
                    .Include(p => p.Prefecture)
                    .Include(p => p.Diets)
                    .Include(p => p.Allergens)
                    .AsSplitQuery()
                    .FirstOrDefaultAsync(p => p.ProductID == productID);
        }
        public async Task AddNewProductAsync(Product product)
        {
            await _dbContext.Products.AddAsync(product);
            await _dbContext.SaveChangesAsync();
        }
        public async Task UpdateProductAsync(Product product)
        {
            // products loaded by GetProductByIDAsync are already tracked, diets/allergens included
            if (_dbContext.Entry(product).State == EntityState.Detached)
                _dbContext.Products.Update(product);
            await _dbContext.SaveChangesAsync();
        }
        public async Task DeleteProductAsync(int productID)
        {
            var existingProduct = await GetProductByIDAsync(productID);
            if (existingProduct != null)
            {
                var galleryImages = await _dbContext.ProductImages
                    .Where(pi => pi.ProductID == productID)
                    .ToListAsync();
                if (galleryImages.Count > 0)
                    _dbContext.ProductImages.RemoveRange(galleryImages);

                _dbContext.Products.Remove(existingProduct);
                await _dbContext.SaveChangesAsync();
            }
        }
    }
}
