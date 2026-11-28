using E_CommerceWebApp.Models;
using E_CommerceWebApp.Services.Interfaces;
using E_CommerceWebApp.Services.Repositories.Interfaces;
using E_CommerceWebApp.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Localization;

namespace E_CommerceWebApp.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepo _orderRepo;
        private readonly ICartService _cartService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;
        private readonly ILogger<OrderService> _logger;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public OrderService(
            IOrderRepo orderRepo,
            ICartService cartService,
            UserManager<ApplicationUser> userManager,
            IEmailSender emailSender,
            ILogger<OrderService> logger,
            IStringLocalizer<SharedResource> localizer)
        {
            _orderRepo = orderRepo;
            _cartService = cartService;
            _userManager = userManager;
            _emailSender = emailSender;
            _logger = logger;
            _localizer = localizer;
        }

        public async Task<CheckoutViewModel?> PrepareCheckoutAsync(string userId, int cartId)
        {
            var cart = await _cartService.GetCartAsync(cartId);
            if (cart == null || cart.UserId != userId || !cart.CartItems.Any())
                return null;

            var user = await _userManager.FindByIdAsync(userId);
            string initialName = user != null ? $"{user.FirstName} {user.LastName}".Trim() : string.Empty;

            return new CheckoutViewModel
            {
                FullName = initialName,
                Cart = cart
            };
        }

        public async Task<OrderResult> PlaceOrderAsync(string userId, int cartId, CheckoutViewModel model)
        {
            var cart = await _cartService.GetCartAsync(cartId);
            if (cart == null || cart.UserId != userId || !cart.CartItems.Any())
            {
                return new OrderResult(false, _localizer["Your cart is empty."].Value);
            }

            foreach (var item in cart.CartItems)
            {
                if (item.Product != null && item.Product.UnitsInStock < item.Amount)
                {
                    return new OrderResult(
                        false,
                        _localizer["“{0}” does not have enough stock available ({1} left).", item.Product.ProductName, item.Product.UnitsInStock].Value);
                }
            }

            // Create order with snapshotted prices and deduct stock
            var order = await _orderRepo.ConfirmCartToOrderAsync(cart);

            // Clear cart
            await _cartService.ClearCartAsync(cartId);

            // Fetch complete order with item details
            var completeOrder = await _orderRepo.GetOrderDetailsByIdAsync(order.OrderId);

            // Send confirmation email (resilient to SMTP configuration in dev)
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user != null && !string.IsNullOrWhiteSpace(user.Email))
                {
                    decimal total = completeOrder?.OrderItems?.Sum(i => i.SinglePrice * i.Amount) ?? 0;
                    string subject = $"Oyatsu — Order #{order.OrderId} Confirmation";
                    string body = $@"
                        <h2>Thank you for your order!</h2>
                        <p>Your order <strong>#{order.OrderId}</strong> has been received and is being prepared.</p>
                        <p><strong>Deliver to:</strong> {model.FullName}<br />{model.StreetAddress}, {model.City} {model.PostalCode}</p>
                        <p><strong>Total:</strong> ${total:0.00}</p>
                        <p>Oyatsu (おやつ) — Authentic Japanese snacks.</p>";

                    await _emailSender.SendEmailAsync(user.Email, subject, body);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to send confirmation email for order {OrderId}", order.OrderId);
            }

            return new OrderResult(true, null, completeOrder ?? order);
        }

        public async Task<Order?> GetOrderDetailsForUserAsync(int orderId, string userId)
        {
            var order = await _orderRepo.GetOrderDetailsByIdAsync(orderId);
            if (order == null || order.UserId != userId)
                return null;

            return order;
        }

        public async Task<IEnumerable<Order>> GetUserOrdersAsync(string userId)
        {
            return await _orderRepo.GetUserOrdersAsync(userId);
        }

        public async Task<IEnumerable<Order>> GetAdminOrdersAsync(OrderStatus? status = null)
        {
            return await _orderRepo.GetAllOrdersAsync(status);
        }

        public async Task<Order?> GetAdminOrderDetailsAsync(int orderId)
        {
            return await _orderRepo.GetOrderDetailsByIdAsync(orderId);
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus status)
        {
            return await _orderRepo.UpdateOrderStatusAsync(orderId, status);
        }
    }
}
