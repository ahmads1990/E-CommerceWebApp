using E_CommerceWebApp.Models;
using E_CommerceWebApp.Services;
using E_CommerceWebApp.Services.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace E_CommerceWebApp.Tests
{
    [TestFixture]
    public class AdminServiceTests
    {
        private SqliteConnection _connection = null!;
        private ApplicationDBContext _dbContext = null!;
        private AdminService _adminService = null!;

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

            var user = new ApplicationUser { Id = "u1", UserName = "u1@oyatsu.jp", Email = "u1@oyatsu.jp", FirstName = "Kenji", LastName = "Sato" };
            _dbContext.Users.Add(user);

            var cat = new Category { CategoryID = 1, CategoryName = "Traditional Sweets", Color = "matcha" };
            _dbContext.Categories.Add(cat);

            var p1 = new Product { ProductID = 1, ProductName = "Matcha Mochi", Description = "Desc", Price = 10m, UnitsInStock = 3, CategoryId = 1 };
            var p2 = new Product { ProductID = 2, ProductName = "Yuzu Candy", Description = "Desc", Price = 5m, UnitsInStock = 0, CategoryId = 1 };
            var p3 = new Product { ProductID = 3, ProductName = "Castella Cake", Description = "Desc", Price = 15m, UnitsInStock = 40, CategoryId = 1 };
            _dbContext.Products.AddRange(p1, p2, p3);

            _dbContext.Orders.AddRange(
                new Order
                {
                    OrderId = 1,
                    UserId = "u1",
                    OrderStatus = OrderStatus.Delivered,
                    TimeCreated = DateTime.UtcNow.AddDays(-2),
                    OrderItems = new List<OrderItem>
                    {
                        new() { ProductID = 1, Amount = 4, SinglePrice = 10m },
                        new() { ProductID = 2, Amount = 2, SinglePrice = 5m }
                    }
                },
                new Order
                {
                    OrderId = 2,
                    UserId = "u1",
                    OrderStatus = OrderStatus.Waiting,
                    TimeCreated = DateTime.UtcNow.AddDays(-1),
                    OrderItems = new List<OrderItem>
                    {
                        new() { ProductID = 3, Amount = 1, SinglePrice = 15m }
                    }
                },
                new Order
                {
                    OrderId = 3,
                    UserId = "u1",
                    OrderStatus = OrderStatus.Cancelled,
                    TimeCreated = DateTime.UtcNow,
                    OrderItems = new List<OrderItem>
                    {
                        new() { ProductID = 3, Amount = 10, SinglePrice = 15m }
                    }
                }
            );

            _dbContext.SaveChanges();

            _adminService = new AdminService(new OrderRepo(_dbContext), new ProductRepo(_dbContext));
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext.Dispose();
            _connection.Dispose();
        }

        [Test]
        public async Task GetDashboardAsync_ComputesRevenueOrderCountsTopProductsAndStockAlerts()
        {
            var dash = await _adminService.GetDashboardAsync();

            // Revenue excludes cancelled Order #3: (4*10 + 2*5) + (1*15) = 65.00
            Assert.That(dash.TotalRevenue, Is.EqualTo(65m));
            Assert.That(dash.TotalOrders, Is.EqualTo(3));
            Assert.That(dash.DeliveredOrders, Is.EqualTo(1));
            Assert.That(dash.WaitingOrders, Is.EqualTo(1));
            Assert.That(dash.CancelledOrders, Is.EqualTo(1));

            // Inventory metrics: p1 (3 -> low), p2 (0 -> out), p3 (40 -> ok)
            Assert.That(dash.TotalProducts, Is.EqualTo(3));
            Assert.That(dash.LowStockCount, Is.EqualTo(1));
            Assert.That(dash.OutOfStockCount, Is.EqualTo(1));
            Assert.That(dash.LowStockProducts.Select(p => p.ProductID), Is.EqualTo(new[] { 2, 1 }));

            // Top products: p1 (4 sold, $40), p2 (2 sold, $10), p3 (1 sold, $15)
            Assert.That(dash.TopProducts, Has.Count.EqualTo(3));
            Assert.That(dash.TopProducts[0].ProductID, Is.EqualTo(1));
            Assert.That(dash.TopProducts[0].UnitsSold, Is.EqualTo(4));
            Assert.That(dash.TopProducts[0].Revenue, Is.EqualTo(40m));
        }
    }
}

