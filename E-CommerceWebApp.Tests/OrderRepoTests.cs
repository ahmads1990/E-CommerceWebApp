using E_CommerceWebApp.Models;
using E_CommerceWebApp.Services;
using E_CommerceWebApp.Services.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace E_CommerceWebApp.Tests
{
    [TestFixture]
    public class OrderRepoTests
    {
        private SqliteConnection _connection;
        private ApplicationDBContext _dbContext;
        private OrderRepo _orderRepo;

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

            _dbContext.Users.AddRange(
                new ApplicationUser { Id = "user456", UserName = "user456", FirstName = "User", LastName = "456" },
                new ApplicationUser { Id = "alice", UserName = "alice", FirstName = "Alice", LastName = "Smith" },
                new ApplicationUser { Id = "bob", UserName = "bob", FirstName = "Bob", LastName = "Jones" }
            );

            var category = new Category { CategoryID = 1, CategoryName = "Snacks", Color = "ume" };
            _dbContext.Categories.Add(category);

            var product = new Product { ProductID = 1, ProductName = "Tokyo Banana", Description = "Banana sponge cake", Price = 12.50m, CategoryId = 1 };
            _dbContext.Products.Add(product);
            _dbContext.SaveChanges();

            _orderRepo = new OrderRepo(_dbContext);
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext.Dispose();
            _connection.Dispose();
        }

        [Test]
        public async Task ConfirmCartToOrderAsync_CreatesOrderWithWaitingStatusAndSnapshotsPrice()
        {
            var cart = new Cart
            {
                Id = 1,
                UserId = "user456",
                TimeCreated = DateTime.UtcNow,
                CartItems = new List<CartItem>
                {
                    new CartItem
                    {
                        ID = 1,
                        CartID = 1,
                        ProductID = 1,
                        Product = _dbContext.Products.First(p => p.ProductID == 1),
                        Amount = 3
                    }
                }
            };

            var order = await _orderRepo.ConfirmCartToOrderAsync(cart);

            Assert.That(order, Is.Not.Null);
            Assert.That(order.OrderStatus, Is.EqualTo(OrderStatus.Waiting));
            Assert.That(order.UserId, Is.EqualTo("user456"));
            Assert.That(order.OrderItems.Count, Is.EqualTo(1));
            Assert.That(order.OrderItems.First().ProductID, Is.EqualTo(1));
            Assert.That(order.OrderItems.First().Amount, Is.EqualTo(3));
            Assert.That(order.OrderItems.First().SinglePrice, Is.EqualTo(12.50m));
        }

        [Test]
        public async Task UpdateOrderStatusAsync_TransitionsToShippingAndSetsTimeConfirmed()
        {
            var order = new Order
            {
                UserId = "user456",
                OrderStatus = OrderStatus.Waiting,
                TimeCreated = DateTime.UtcNow,
                OrderItems = new List<OrderItem>()
            };
            await _dbContext.Orders.AddAsync(order);
            await _dbContext.SaveChangesAsync();

            bool updated = await _orderRepo.ConfirmOrderAsync(order.OrderId);
            Assert.That(updated, Is.True);

            var savedOrder = await _orderRepo.GetOrderById(order.OrderId);
            Assert.That(savedOrder!.OrderStatus, Is.EqualTo(OrderStatus.Shipping));
            Assert.That(savedOrder.TimeConfirmed, Is.GreaterThan(DateTime.MinValue));
        }

        [Test]
        public async Task UpdateOrderStatusAsync_TransitionsToCancelled()
        {
            var order = new Order
            {
                UserId = "user456",
                OrderStatus = OrderStatus.Waiting,
                TimeCreated = DateTime.UtcNow,
                OrderItems = new List<OrderItem>()
            };
            await _dbContext.Orders.AddAsync(order);
            await _dbContext.SaveChangesAsync();

            bool cancelled = await _orderRepo.CancelOrderAsync(order.OrderId);
            Assert.That(cancelled, Is.True);

            var savedOrder = await _orderRepo.GetOrderById(order.OrderId);
            Assert.That(savedOrder!.OrderStatus, Is.EqualTo(OrderStatus.Cancelled));
        }

        [Test]
        public async Task GetUserOrdersAsync_ReturnsOnlyOrdersForSpecificUser()
        {
            var order1 = new Order { UserId = "alice", OrderStatus = OrderStatus.Waiting, TimeCreated = DateTime.UtcNow, OrderItems = new List<OrderItem>() };
            var order2 = new Order { UserId = "bob", OrderStatus = OrderStatus.Waiting, TimeCreated = DateTime.UtcNow, OrderItems = new List<OrderItem>() };
            _dbContext.Orders.AddRange(order1, order2);
            await _dbContext.SaveChangesAsync();

            var aliceOrders = await _orderRepo.GetUserOrdersAsync("alice");
            Assert.That(aliceOrders.Count(), Is.EqualTo(1));
            Assert.That(aliceOrders.First().UserId, Is.EqualTo("alice"));

            var emptyOrders = await _orderRepo.GetUserOrdersAsync("");
            Assert.That(emptyOrders.Count(), Is.EqualTo(0));
        }
    }
}
