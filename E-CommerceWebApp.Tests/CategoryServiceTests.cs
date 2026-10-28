using E_CommerceWebApp.Models;
using E_CommerceWebApp.Services;
using E_CommerceWebApp.Services.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using NUnit.Framework;

namespace E_CommerceWebApp.Tests
{
    public class TestStringLocalizer : IStringLocalizer<SharedResource>
    {
        public LocalizedString this[string name] => new LocalizedString(name, name);
        public LocalizedString this[string name, params object[] arguments] =>
            new LocalizedString(name, string.Format(name, arguments));
        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) => Enumerable.Empty<LocalizedString>();
    }

    [TestFixture]
    public class CategoryServiceTests
    {
        private SqliteConnection _connection;
        private ApplicationDBContext _dbContext;
        private CategoryRepo _categoryRepo;
        private ProductRepo _productRepo;
        private CategoryService _categoryService;

        [SetUp]
        public void Setup()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDBContext>()
                .UseSqlite(_connection)
                .Options;

            _dbContext = new ApplicationDBContext(options);
            _dbContext.Database.EnsureCreated();

            _categoryRepo = new CategoryRepo(_dbContext);
            _productRepo = new ProductRepo(_dbContext);

            _categoryService = new CategoryService(_categoryRepo, _productRepo, new TestStringLocalizer());
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext.Dispose();
            _connection.Dispose();
        }

        [Test]
        public async Task CreateCategoryAsync_RequiresNameAndValidColor()
        {
            // Empty name
            var res1 = await _categoryService.CreateCategoryAsync(new Category { CategoryName = "  ", Color = "ume" });
            Assert.That(res1.Success, Is.False);

            // Invalid color
            var res2 = await _categoryService.CreateCategoryAsync(new Category { CategoryName = "Candy", Color = "invalid_yellow" });
            Assert.That(res2.Success, Is.False);

            // Valid
            var res3 = await _categoryService.CreateCategoryAsync(new Category { CategoryName = "Candy", Color = "sakura" });
            Assert.That(res3.Success, Is.True);
            Assert.That(res3.Category!.CategoryID, Is.GreaterThan(0));

            // Duplicate name
            var res4 = await _categoryService.CreateCategoryAsync(new Category { CategoryName = "Candy", Color = "matcha" });
            Assert.That(res4.Success, Is.False);
        }

        [Test]
        public async Task DeleteCategoryAsync_BlocksDeletionWhenCategoryHasProducts()
        {
            var cat = new Category { CategoryName = "Drinks", Color = "sora" };
            await _categoryService.CreateCategoryAsync(cat);

            var product = new Product
            {
                ProductName = "Ramune",
                Description = "Japanese carbonated soft drink",
                Price = 2.50m,
                CategoryId = cat.CategoryID
            };
            await _dbContext.Products.AddAsync(product);
            await _dbContext.SaveChangesAsync();

            // Should be blocked
            var result = await _categoryService.DeleteCategoryAsync(cat.CategoryID);
            Assert.That(result.Success, Is.False);
            Assert.That(result.ErrorMessage, Does.Contain("still has products"));

            // Remove product, now deletion succeeds
            _dbContext.Products.Remove(product);
            await _dbContext.SaveChangesAsync();

            var successResult = await _categoryService.DeleteCategoryAsync(cat.CategoryID);
            Assert.That(successResult.Success, Is.True);
        }
    }
}
