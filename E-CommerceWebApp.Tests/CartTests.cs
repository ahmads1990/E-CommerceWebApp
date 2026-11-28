using E_CommerceWebApp.Models;
using E_CommerceWebApp.Services;
using E_CommerceWebApp.Services.Interfaces;
using E_CommerceWebApp.Services.Repositories;
using E_CommerceWebApp.Services.Repositories.Interfaces;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace E_CommerceWebApp.Tests
{
    [TestFixture]
    public class CartTests
    {
        private SqliteConnection _connection;
        private ApplicationDBContext _dbContext;
        private ICartRepo _cartRepo;
        private IProductRepo _productRepo;
        private ICartService _cartService;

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

            // Seed users, category and products
            _dbContext.Users.AddRange(
                new ApplicationUser { Id = "user123", UserName = "user123", FirstName = "User", LastName = "123" },
                new ApplicationUser { Id = "user1", UserName = "user1", FirstName = "User", LastName = "1" },
                new ApplicationUser { Id = "user2", UserName = "user2", FirstName = "User", LastName = "2" }
            );

            var category = new Category { CategoryID = 1, CategoryName = "Snacks", Color = "matcha" };
            _dbContext.Categories.Add(category);

            var product1 = new Product { ProductID = 1, ProductName = "Matcha Cookie", Description = "A crisp matcha cookie", Price = 3.50m, UnitsInStock = 100, CategoryId = 1 };
            var product2 = new Product { ProductID = 2, ProductName = "Senbei Rice Cracker", Description = "Traditional roasted senbei", Price = 2.00m, UnitsInStock = 100, CategoryId = 1 };
            _dbContext.Products.AddRange(product1, product2);
            _dbContext.SaveChanges();

            _cartRepo = new CartRepo(_dbContext);
            _productRepo = new ProductRepo(_dbContext);
            _cartService = new CartService(_cartRepo, _productRepo);
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext.Dispose();
            _connection.Dispose();
        }

        [Test]
        public async Task CreateUserCartAsync_CreatesAndReturnsNewCart()
        {
            var cart = await _cartService.GetOrCreateUserCartAsync("user123");

            Assert.That(cart, Is.Not.Null);
            Assert.That(cart.UserId, Is.EqualTo("user123"));
            Assert.That(cart.Id, Is.GreaterThan(0));

            // Calling again returns existing cart
            var sameCart = await _cartService.GetOrCreateUserCartAsync("user123");
            Assert.That(sameCart.Id, Is.EqualTo(cart.Id));
        }

        [Test]
        public async Task AddProductToCartAsync_AddsNewItemAndIncrementsOnSubsequentAdd()
        {
            var cart = await _cartService.GetOrCreateUserCartAsync("user123");

            bool added = await _cartService.AddProductToCartAsync(cart.Id, 1);
            Assert.That(added, Is.True);

            int count = await _cartService.GetCartItemCountAsync(cart.Id);
            Assert.That(count, Is.EqualTo(1));

            // Add again increments quantity
            await _cartService.AddProductToCartAsync(cart.Id, 1);
            count = await _cartService.GetCartItemCountAsync(cart.Id);
            Assert.That(count, Is.EqualTo(2));
        }

        [Test]
        public async Task AddProductToCartAsync_FailsForNonExistentProduct()
        {
            var cart = await _cartService.GetOrCreateUserCartAsync("user123");

            bool added = await _cartService.AddProductToCartAsync(cart.Id, 9999);
            Assert.That(added, Is.False);
        }

        [Test]
        public async Task AddProductToCartAsync_FailsWhenOutOfStockOrExceedsStock()
        {
            var soldOut = new Product { ProductID = 3, ProductName = "Limited Yuzu Candy", Description = "Sold out", Price = 4.00m, UnitsInStock = 0, CategoryId = 1 };
            var scarce = new Product { ProductID = 4, ProductName = "Rare Mochi", Description = "Only 1 left", Price = 5.00m, UnitsInStock = 1, CategoryId = 1 };
            _dbContext.Products.AddRange(soldOut, scarce);
            await _dbContext.SaveChangesAsync();

            var cart = await _cartService.GetOrCreateUserCartAsync("user123");

            // Out-of-stock item cannot be added
            Assert.That(await _cartService.AddProductToCartAsync(cart.Id, 3), Is.False);

            // Scarce item (stock=1) can be added once, but second add is blocked
            Assert.That(await _cartService.AddProductToCartAsync(cart.Id, 4), Is.True);
            Assert.That(await _cartService.AddProductToCartAsync(cart.Id, 4), Is.False);
        }

        [Test]
        public async Task UpdateItemQuantityAsync_UpdatesAndEnforcesBounds()
        {
            var cart = await _cartService.GetOrCreateUserCartAsync("user123");
            await _cartService.AddProductToCartAsync(cart.Id, 1);

            var fullCart = await _cartService.GetCartAsync(cart.Id);
            var item = fullCart!.CartItems.First();

            // Valid update
            bool updated = await _cartService.UpdateItemQuantityAsync(cart.Id, item.ID, 5);
            Assert.That(updated, Is.True);

            int count = await _cartService.GetCartItemCountAsync(cart.Id);
            Assert.That(count, Is.EqualTo(5));

            // Clamp max 99
            await _cartService.UpdateItemQuantityAsync(cart.Id, item.ID, 500);
            count = await _cartService.GetCartItemCountAsync(cart.Id);
            Assert.That(count, Is.EqualTo(99));

            // Clamp min 1
            await _cartService.UpdateItemQuantityAsync(cart.Id, item.ID, -10);
            count = await _cartService.GetCartItemCountAsync(cart.Id);
            Assert.That(count, Is.EqualTo(1));

            // Clamp to product UnitsInStock when stock < 99
            var product = await _dbContext.Products.FindAsync(1);
            product!.UnitsInStock = 7;
            await _dbContext.SaveChangesAsync();

            await _cartService.UpdateItemQuantityAsync(cart.Id, item.ID, 20);
            count = await _cartService.GetCartItemCountAsync(cart.Id);
            Assert.That(count, Is.EqualTo(7));
        }

        [Test]
        public async Task RemoveItemAsync_RemovesItemFromCart()
        {
            var cart = await _cartService.GetOrCreateUserCartAsync("user123");
            await _cartService.AddProductToCartAsync(cart.Id, 1);
            await _cartService.AddProductToCartAsync(cart.Id, 2);

            var fullCart = await _cartService.GetCartAsync(cart.Id);
            var item1 = fullCart!.CartItems.First(i => i.ProductID == 1);

            bool removed = await _cartService.RemoveItemAsync(cart.Id, item1.ID);
            Assert.That(removed, Is.True);

            var updatedCart = await _cartService.GetCartAsync(cart.Id);
            Assert.That(updatedCart!.CartItems.Count, Is.EqualTo(1));
            Assert.That(updatedCart.CartItems.Any(i => i.ProductID == 1), Is.False);
        }

        [Test]
        public async Task ClearCartAsync_RemovesAllItems()
        {
            var cart = await _cartService.GetOrCreateUserCartAsync("user123");
            await _cartService.AddProductToCartAsync(cart.Id, 1);
            await _cartService.AddProductToCartAsync(cart.Id, 2);

            bool cleared = await _cartService.ClearCartAsync(cart.Id);
            Assert.That(cleared, Is.True);

            int count = await _cartService.GetCartItemCountAsync(cart.Id);
            Assert.That(count, Is.EqualTo(0));
        }

        [Test]
        public async Task OwnsItemAsync_ReturnsFalseForCrossCartAccess()
        {
            var cart1 = await _cartService.GetOrCreateUserCartAsync("user1");
            var cart2 = await _cartService.GetOrCreateUserCartAsync("user2");

            await _cartService.AddProductToCartAsync(cart1.Id, 1);
            var itemInCart1 = (await _cartService.GetCartAsync(cart1.Id))!.CartItems.First();

            // Cart2 does not own item from Cart1
            bool owns = await _cartService.OwnsItemAsync(cart2.Id, itemInCart1.ID);
            Assert.That(owns, Is.False);

            // Cannot remove item from another cart
            bool removed = await _cartService.RemoveItemAsync(cart2.Id, itemInCart1.ID);
            Assert.That(removed, Is.False);
        }
    }
}
