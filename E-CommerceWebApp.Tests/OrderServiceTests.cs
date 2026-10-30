using E_CommerceWebApp.Models;
using E_CommerceWebApp.Services;
using E_CommerceWebApp.Services.Repositories;
using E_CommerceWebApp.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;

namespace E_CommerceWebApp.Tests
{
    public class FakeEmailSender : IEmailSender
    {
        public List<(string Email, string Subject, string HtmlMessage)> SentEmails { get; } = new();

        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            SentEmails.Add((email, subject, htmlMessage));
            return Task.CompletedTask;
        }
    }

    [TestFixture]
    public class OrderServiceTests
    {
        private SqliteConnection _connection = null!;
        private ApplicationDBContext _dbContext = null!;
        private OrderRepo _orderRepo = null!;
        private CartRepo _cartRepo = null!;
        private ProductRepo _productRepo = null!;
        private CartService _cartService = null!;
        private UserManager<ApplicationUser> _userManager = null!;
        private FakeEmailSender _emailSender = null!;
        private OrderService _orderService = null!;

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

            var user = new ApplicationUser
            {
                Id = "user123",
                UserName = "user123@example.com",
                NormalizedUserName = "USER123@EXAMPLE.COM",
                Email = "user123@example.com",
                NormalizedEmail = "USER123@EXAMPLE.COM",
                FirstName = "Taro",
                LastName = "Yamada"
            };
            _dbContext.Users.Add(user);

            var otherUser = new ApplicationUser
            {
                Id = "user456",
                UserName = "user456@example.com",
                NormalizedUserName = "USER456@EXAMPLE.COM",
                Email = "user456@example.com",
                NormalizedEmail = "USER456@EXAMPLE.COM",
                FirstName = "Hanako",
                LastName = "Tanaka"
            };
            _dbContext.Users.Add(otherUser);

            var cat = new Category { CategoryID = 1, CategoryName = "Rice Crackers", Color = "ume" };
            _dbContext.Categories.Add(cat);

            var prod = new Product
            {
                ProductID = 1,
                ProductName = "Senbei",
                Description = "Crispy rice snack",
                Price = 8.50m,
                UnitsInStock = 20,
                CategoryId = 1
            };
            _dbContext.Products.Add(prod);
            _dbContext.SaveChanges();

            _orderRepo = new OrderRepo(_dbContext);
            _cartRepo = new CartRepo(_dbContext);
            _productRepo = new ProductRepo(_dbContext);
            _cartService = new CartService(_cartRepo, _productRepo);

            var userStore = new UserStore<ApplicationUser>(_dbContext);
            var passwordHasher = new PasswordHasher<ApplicationUser>();
            _userManager = new UserManager<ApplicationUser>(
                userStore,
                null!,
                passwordHasher,
                null!,
                null!,
                null!,
                null!,
                null!,
                null!);

            _emailSender = new FakeEmailSender();
            _orderService = new OrderService(
                _orderRepo,
                _cartService,
                _userManager,
                _emailSender,
                NullLogger<OrderService>.Instance,
                new TestStringLocalizer());
        }

        [TearDown]
        public void TearDown()
        {
            _userManager.Dispose();
            _dbContext.Dispose();
            _connection.Dispose();
        }

        [Test]
        public async Task PrepareCheckoutAsync_ReturnsNull_WhenCartEmpty()
        {
            var cart = new Cart { Id = 10, UserId = "user123", TimeCreated = DateTime.UtcNow };
            _dbContext.Carts.Add(cart);
            await _dbContext.SaveChangesAsync();

            var result = await _orderService.PrepareCheckoutAsync("user123", 10);
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task PrepareCheckoutAsync_ReturnsNull_WhenCartBelongsToAnotherUser()
        {
            var cart = new Cart { Id = 10, UserId = "user456", TimeCreated = DateTime.UtcNow };
            cart.CartItems = new List<CartItem>
            {
                new CartItem { ID = 1, CartID = 10, ProductID = 1, Amount = 1 }
            };
            _dbContext.Carts.Add(cart);
            await _dbContext.SaveChangesAsync();

            var result = await _orderService.PrepareCheckoutAsync("user123", 10);
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task PrepareCheckoutAsync_ReturnsModelWithUserAndCart_WhenValid()
        {
            var cart = new Cart { Id = 10, UserId = "user123", TimeCreated = DateTime.UtcNow };
            cart.CartItems = new List<CartItem>
            {
                new CartItem { ID = 1, CartID = 10, ProductID = 1, Amount = 2 }
            };
            _dbContext.Carts.Add(cart);
            await _dbContext.SaveChangesAsync();

            var result = await _orderService.PrepareCheckoutAsync("user123", 10);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.FullName, Is.EqualTo("Taro Yamada"));
            Assert.That(result.Cart, Is.Not.Null);
            Assert.That(result.Cart!.CartItems.Count, Is.EqualTo(1));
        }

        [Test]
        public async Task PlaceOrderAsync_Fails_WhenCartIsEmpty()
        {
            var cart = new Cart { Id = 10, UserId = "user123", TimeCreated = DateTime.UtcNow };
            _dbContext.Carts.Add(cart);
            await _dbContext.SaveChangesAsync();

            var model = new CheckoutViewModel
            {
                FullName = "Taro Yamada",
                StreetAddress = "123 Sakura Way",
                City = "Tokyo",
                PostalCode = "100-0001",
                PhoneNumber = "+81-3-1234-5678"
            };

            var result = await _orderService.PlaceOrderAsync("user123", 10, model);
            Assert.That(result.Success, Is.False);
            Assert.That(result.Order, Is.Null);
        }

        [Test]
        public async Task PlaceOrderAsync_Fails_WhenInsufficientStock()
        {
            var prod = await _dbContext.Products.FindAsync(1);
            prod!.UnitsInStock = 2;

            var cart = new Cart { Id = 10, UserId = "user123", TimeCreated = DateTime.UtcNow };
            cart.CartItems = new List<CartItem>
            {
                new CartItem { ID = 1, CartID = 10, ProductID = 1, Amount = 5 }
            };
            _dbContext.Carts.Add(cart);
            await _dbContext.SaveChangesAsync();

            var model = new CheckoutViewModel
            {
                FullName = "Taro Yamada",
                StreetAddress = "123 Sakura Way",
                City = "Tokyo",
                PostalCode = "100-0001",
                PhoneNumber = "+81-3-1234-5678"
            };

            var result = await _orderService.PlaceOrderAsync("user123", 10, model);
            Assert.That(result.Success, Is.False);
            Assert.That(result.ErrorMessage, Does.Contain("Senbei"));
            Assert.That(prod.UnitsInStock, Is.EqualTo(2));
        }

        [Test]
        public async Task PlaceOrderAsync_CreatesOrder_DeductsStock_ClearsCart_AndSendsEmail()
        {
            var cart = new Cart { Id = 10, UserId = "user123", TimeCreated = DateTime.UtcNow };
            cart.CartItems = new List<CartItem>
            {
                new CartItem { ID = 1, CartID = 10, ProductID = 1, Amount = 3 }
            };
            _dbContext.Carts.Add(cart);
            await _dbContext.SaveChangesAsync();

            var model = new CheckoutViewModel
            {
                FullName = "Taro Yamada",
                StreetAddress = "123 Sakura Way",
                City = "Tokyo",
                PostalCode = "100-0001",
                PhoneNumber = "+81-3-1234-5678"
            };

            var result = await _orderService.PlaceOrderAsync("user123", 10, model);

            Assert.That(result.Success, Is.True);
            Assert.That(result.Order, Is.Not.Null);
            Assert.That(result.Order!.OrderStatus, Is.EqualTo(OrderStatus.Waiting));
            Assert.That(result.Order.OrderItems.Count(), Is.EqualTo(1));
            Assert.That(result.Order.OrderItems.First().SinglePrice, Is.EqualTo(8.50m));

            // Stock should be decremented from 20 to 17
            var prodInDb = await _dbContext.Products.FindAsync(1);
            Assert.That(prodInDb!.UnitsInStock, Is.EqualTo(17));

            // Cart should now be empty
            var cartInDb = await _dbContext.Carts.Include(c => c.CartItems).FirstOrDefaultAsync(c => c.Id == 10);
            Assert.That(cartInDb!.CartItems, Is.Empty);

            // Email sent
            Assert.That(_emailSender.SentEmails, Has.Count.EqualTo(1));
            Assert.That(_emailSender.SentEmails[0].Email, Is.EqualTo("user123@example.com"));
            Assert.That(_emailSender.SentEmails[0].Subject, Does.Contain(result.Order.OrderId.ToString()));
        }

        [Test]
        public async Task GetOrderDetailsForUserAsync_BlocksCrossUserAccess()
        {
            var order = new Order
            {
                OrderId = 1,
                UserId = "user456",
                TimeConfirmed = DateTime.UtcNow,
                OrderStatus = OrderStatus.Waiting
            };
            _dbContext.Orders.Add(order);
            await _dbContext.SaveChangesAsync();

            // user123 requests user456's order
            var result = await _orderService.GetOrderDetailsForUserAsync(1, "user123");
            Assert.That(result, Is.Null);

            // user456 requests their own order
            var ownResult = await _orderService.GetOrderDetailsForUserAsync(1, "user456");
            Assert.That(ownResult, Is.Not.Null);
            Assert.That(ownResult!.OrderId, Is.EqualTo(1));
        }

        [Test]
        public async Task GetAdminOrdersAsync_FiltersByStatusCorrectly()
        {
            _dbContext.Orders.AddRange(
                new Order { OrderId = 1, UserId = "user123", OrderStatus = OrderStatus.Waiting, TimeConfirmed = DateTime.UtcNow },
                new Order { OrderId = 2, UserId = "user123", OrderStatus = OrderStatus.Shipping, TimeConfirmed = DateTime.UtcNow },
                new Order { OrderId = 3, UserId = "user456", OrderStatus = OrderStatus.Delivered, TimeConfirmed = DateTime.UtcNow }
            );
            await _dbContext.SaveChangesAsync();

            var allOrders = (await _orderService.GetAdminOrdersAsync()).ToList();
            Assert.That(allOrders, Has.Count.EqualTo(3));

            var shippingOrders = (await _orderService.GetAdminOrdersAsync(OrderStatus.Shipping)).ToList();
            Assert.That(shippingOrders, Has.Count.EqualTo(1));
            Assert.That(shippingOrders[0].OrderId, Is.EqualTo(2));
        }

        [Test]
        public async Task UpdateOrderStatusAsync_UpdatesStatus_WhenOrderExists()
        {
            var order = new Order
            {
                OrderId = 10,
                UserId = "user123",
                OrderStatus = OrderStatus.Waiting,
                TimeConfirmed = DateTime.UtcNow
            };
            _dbContext.Orders.Add(order);
            await _dbContext.SaveChangesAsync();

            var updated = await _orderService.UpdateOrderStatusAsync(10, OrderStatus.Shipping);
            Assert.That(updated, Is.True);

            var inDb = await _dbContext.Orders.FindAsync(10);
            Assert.That(inDb!.OrderStatus, Is.EqualTo(OrderStatus.Shipping));
        }
    }
}
