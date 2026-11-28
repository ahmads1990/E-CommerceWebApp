using E_CommerceWebApp.Models;
using E_CommerceWebApp.Services;
using E_CommerceWebApp.Services.Repositories;
using E_CommerceWebApp.Services.Repositories.Interfaces;
using E_CommerceWebApp.ViewModel;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_CommerceWebApp.Tests
{
    [TestFixture]
    public class ProductRepoTests
    {
        ApplicationDBContext dbContext;
        IProductRepo productRepo;
        SqliteConnection connection;
        public IEnumerable<Product> GetProductsSeedData()
        {
            return new List<Product>()
            {
                new Product
                {
                    ProductID = 100,
                    ProductName = "product1",
                    ProductImage = null,
                    Price = 10,
                    Description = "product1 Description",
                    CategoryId = 1,
                    PrefectureId = 40 // Fukuoka, seeded by the model
                },
                new Product
                {
                    ProductID = 200,
                    ProductName = "product2",
                    ProductImage = null,
                    Price = 20,
                    Description = "product2 Description",
                    CategoryId = 1
                }
            };
        }
        [SetUp]
        public void Setup()
        {
            connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDBContext>()
                .UseSqlite(connection)
                .Options;

            // seeding context
            using (var context = new ApplicationDBContext(options))
            {
                context.Database.EnsureCreated();
                context.Categories.Add(new Category { CategoryID = 1, CategoryName = "category1" });
                var products = GetProductsSeedData().ToList();
                products[0].Diets.Add(context.Diets.Single(d => d.Name == "Vegan"));
                context.Products.AddRange(products);
                context.SaveChanges();
            }
            // testing context
            dbContext = new ApplicationDBContext(options);
        }
        [TearDown]
        public void TearDown()
        {
            dbContext.Dispose();
            connection.Close();
        }
        // naming = method name (Testing)_Input State_ Expected Output
        [Test]
        public void GetAllProducts_ValidData_NotNull()
        {
            // Arrange
            productRepo = new ProductRepo(dbContext);
            // Act
            var result = productRepo.GetAllProductsAsync();
            // Assert
            Assert.That(result, Is.Not.Null);
        }
        [Test]
        public async Task GetProductByID_ValidID_ReturnProductAsync()
        {
            int productId = 100; // ensured in seed data
            productRepo = new ProductRepo(dbContext);

            var result = await productRepo.GetProductByIDAsync(productId);

            Assert.That(result.ProductID, Is.EqualTo(productId));
        }
        [Test]
        [TestCase(-100)]
        [TestCase(0)]
        public async Task GetProductByID_InValidID_Null(int id)
        {
            productRepo = new ProductRepo(dbContext);

            var result = await productRepo.GetProductByIDAsync(id);

            Assert.That(result, Is.Null);
        }
        [Test]
        public void AddNewProduct_ValidProduct_Pass()
        {
            productRepo = new ProductRepo(dbContext);
            var product = new Product
            {
                ProductID = 1000,
                ProductName = "product",
                ProductImage = null,
                Price = 10,
                Description = "product Description",
                CategoryId = 1
            };

            productRepo.AddNewProductAsync(product);
        }
        [Test]
        public void AddNewProduct_InValidProduct_FailOnNullName()
        {
            productRepo = new ProductRepo(dbContext);
            var product = new Product
            {
                ProductID = 1000,
                ProductName = null,
                ProductImage = null,
                Price = 10,
                Description = "product Description",
                CategoryId = 1
            };

            Assert.ThrowsAsync<DbUpdateException>(() => productRepo.AddNewProductAsync(product));
        }
        [Test]
        public void UpdateProduct_ValidProduct_Pass()
        {
            productRepo = new ProductRepo(dbContext);
            // id from seed
            var product = new Product
            {
                ProductID = 100,
                ProductName = "product",
                ProductImage = null,
                Price = 10,
                Description = "product Description",
                CategoryId = 1
            };

            Assert.DoesNotThrow(() => productRepo.UpdateProductAsync(product));
        }
        [Test]
        public async Task GetFilteredProducts_ByPrefecture_OnlyThatPrefecture()
        {
            productRepo = new ProductRepo(dbContext);

            var result = await productRepo.GetFilteredProductsAsync(new ProductFilter { PrefectureId = 40 }, 1, 10);

            Assert.That(result.Select(p => p.ProductID), Is.EqualTo(new[] { 100 }));
            Assert.That(result.Single().Prefecture!.Kanji, Is.EqualTo("福岡"));
        }
        [Test]
        public async Task GetFilteredProducts_ByDiet_OnlyProductsWithThatDiet()
        {
            productRepo = new ProductRepo(dbContext);
            int vegan = dbContext.Diets.Single(d => d.Name == "Vegan").DietID;

            var result = await productRepo.GetFilteredProductsAsync(new ProductFilter { DietId = vegan }, 1, 10);

            Assert.That(result.Select(p => p.ProductID), Is.EqualTo(new[] { 100 }));
            Assert.That(await productRepo.GetFilteredProductCountAsync(new ProductFilter { DietId = vegan }), Is.EqualTo(1));
        }
        [Test]
        public async Task UpdateProduct_ChangedDietsAndAllergens_Saved()
        {
            productRepo = new ProductRepo(dbContext);
            var product = await productRepo.GetProductByIDAsync(100);

            product.Diets.Clear();
            product.Diets.Add(dbContext.Diets.Single(d => d.Name == "Gluten-Free"));
            product.Allergens.Add(dbContext.Allergens.Single(a => a.Name == "Soy"));
            await productRepo.UpdateProductAsync(product);

            var saved = await new ProductRepo(new ApplicationDBContext(
                new DbContextOptionsBuilder<ApplicationDBContext>().UseSqlite(connection).Options)).GetProductByIDAsync(100);
            Assert.That(saved.Diets.Select(d => d.Name), Is.EqualTo(new[] { "Gluten-Free" }));
            Assert.That(saved.Allergens.Select(a => a.Name), Is.EqualTo(new[] { "Soy" }));
        }
        [Test]
        public async Task LookupRepo_InUse_OnlyListsUsedPrefecturesAndDiets()
        {
            var lookupRepo = new LookupRepo(dbContext);

            var prefectures = await lookupRepo.GetTopPrefecturesAsync(12);
            var diets = await lookupRepo.GetDietsInUseAsync();

            Assert.That(prefectures.Select(p => p.Name), Is.EqualTo(new[] { "Fukuoka" }));
            Assert.That(diets.Select(d => d.Name), Is.EqualTo(new[] { "Vegan" }));
            Assert.That((await lookupRepo.GetPrefecturesAsync()).Count(), Is.EqualTo(47));
        }
        [Test]
        public async Task GetFilteredProducts_SortByPriceAsc_ReturnsAscending()
        {
            productRepo = new ProductRepo(dbContext);
            var result = await productRepo.GetFilteredProductsAsync(new ProductFilter { SortBy = "price_asc" }, 1, 10);
            var prices = result.Select(p => p.Price).ToList();
            Assert.That(prices, Is.EqualTo(prices.OrderBy(p => p).ToList()));
            Assert.That(prices.First(), Is.EqualTo(10m));
            Assert.That(prices.Last(), Is.EqualTo(20m));
        }

        [Test]
        public async Task GetFilteredProducts_SortByPriceDesc_ReturnsDescending()
        {
            productRepo = new ProductRepo(dbContext);
            var result = await productRepo.GetFilteredProductsAsync(new ProductFilter { SortBy = "price_desc" }, 1, 10);
            var prices = result.Select(p => p.Price).ToList();
            Assert.That(prices, Is.EqualTo(prices.OrderByDescending(p => p).ToList()));
            Assert.That(prices.First(), Is.EqualTo(20m));
            Assert.That(prices.Last(), Is.EqualTo(10m));
        }

        [Test]
        public async Task GetFilteredProducts_SortByNameAsc_ReturnsAlphabetical()
        {
            productRepo = new ProductRepo(dbContext);
            var result = await productRepo.GetFilteredProductsAsync(new ProductFilter { SortBy = "name_asc" }, 1, 10);
            var names = result.Select(p => p.ProductName).ToList();
            Assert.That(names, Is.EqualTo(new[] { "product1", "product2" }));
        }

        [Test]
        public async Task GetFilteredProducts_SortByNewest_ReturnsHighestIdFirst()
        {
            productRepo = new ProductRepo(dbContext);
            var result = await productRepo.GetFilteredProductsAsync(new ProductFilter { SortBy = "newest" }, 1, 10);
            var ids = result.Select(p => p.ProductID).ToList();
            Assert.That(ids.First(), Is.EqualTo(200));
            Assert.That(ids.Last(), Is.EqualTo(100));
        }

        [Test]
        public async Task GalleryImages_AddListAndDelete_WorksCorrectly()
        {
            productRepo = new ProductRepo(dbContext);
            var product = await productRepo.GetProductByIDAsync(100);
            product.Images.Add(new ProductImage { ImageData = new byte[] { 1, 2, 3 }, CreatedAt = DateTime.UtcNow, SortOrder = 0 });
            product.Images.Add(new ProductImage { ImageData = new byte[] { 4, 5, 6 }, CreatedAt = DateTime.UtcNow, SortOrder = 1 });
            await productRepo.UpdateProductAsync(product);

            var ids = await productRepo.GetProductGalleryImageIdsAsync(100);
            Assert.That(ids, Has.Count.EqualTo(2));

            var data = await productRepo.GetGalleryImageDataAsync(ids[0]);
            Assert.That(data, Is.EqualTo(new byte[] { 1, 2, 3 }));

            bool deleted = await productRepo.DeleteGalleryImageAsync(100, ids[0]);
            Assert.That(deleted, Is.True);

            var remaining = await productRepo.GetProductGalleryImageIdsAsync(100);
            Assert.That(remaining, Is.EqualTo(new[] { ids[1] }));
        }
    }
}