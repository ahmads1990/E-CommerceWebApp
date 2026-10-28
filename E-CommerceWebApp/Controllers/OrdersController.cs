using System.Security.Claims;
using E_CommerceWebApp.Filters;
using E_CommerceWebApp.Models;
using E_CommerceWebApp.Services.Interfaces;
using E_CommerceWebApp.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace E_CommerceWebApp.Controllers
{
    [Authorize]
    [UserCartFilter]
    public class OrdersController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly ICartService _cartService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public OrdersController(
            IOrderService orderService,
            ICartService cartService,
            IStringLocalizer<SharedResource> localizer)
        {
            _orderService = orderService;
            _cartService = cartService;
            _localizer = localizer;
        }

        // GET: Orders/ (My Orders)
        public async Task<IActionResult> Index()
        {
            string? userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var orders = await _orderService.GetUserOrdersAsync(userId);
            return View(orders);
        }

        // GET: Orders/Details/5
        public async Task<IActionResult> Details(int id)
        {
            string? userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var order = await _orderService.GetOrderDetailsForUserAsync(id, userId);
            if (order == null)
                return NotFound();

            return View(order);
        }

        // GET: Orders/Checkout
        public async Task<IActionResult> Checkout(int cartId)
        {
            string? userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var model = await _orderService.PrepareCheckoutAsync(userId, cartId);
            if (model == null)
            {
                TempData["Error"] = _localizer["Your cart is empty. Add a few snacks before checkout."].Value;
                return RedirectToAction("Index", "Cart");
            }

            return View(model);
        }

        // POST: Orders/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(int cartId, CheckoutViewModel form)
        {
            string? userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            if (!ModelState.IsValid)
            {
                form.Cart = await _cartService.GetCartAsync(cartId);
                return View(form);
            }

            var result = await _orderService.PlaceOrderAsync(userId, cartId, form);
            if (!result.Success || result.Order == null)
            {
                TempData["Error"] = result.ErrorMessage ?? _localizer["Could not place order."].Value;
                form.Cart = await _cartService.GetCartAsync(cartId);
                return View(form);
            }

            TempData["Notice"] = _localizer["Your order #{0} was placed successfully!", result.Order.OrderId].Value;
            return RedirectToAction(nameof(Confirmation), new { id = result.Order.OrderId });
        }

        // GET: Orders/Confirmation/5
        public async Task<IActionResult> Confirmation(int id)
        {
            string? userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var order = await _orderService.GetOrderDetailsForUserAsync(id, userId);
            if (order == null)
                return NotFound();

            return View(order);
        }

        // --- Store Admin ---

        // GET: Orders/Admin
        [Authorize(Policy = CustomPolicies.canAccessAdmin)]
        public async Task<IActionResult> Admin(OrderStatus? status = null)
        {
            var orders = await _orderService.GetAdminOrdersAsync(status);
            ViewData["CurrentStatus"] = status;
            return View(orders);
        }

        // POST: Orders/UpdateStatus
        [HttpPost]
        [Authorize(Policy = CustomPolicies.canAccessAdmin)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int orderId, OrderStatus status, OrderStatus? currentFilter = null)
        {
            bool updated = await _orderService.UpdateOrderStatusAsync(orderId, status);
            if (updated)
            {
                TempData["Notice"] = _localizer["Order #{0} status updated to {1}.", orderId, _localizer[status.ToString()]].Value;
            }
            else
            {
                TempData["Error"] = _localizer["Failed to update order status."].Value;
            }

            return RedirectToAction(nameof(Admin), new { status = currentFilter });
        }
    }
}
