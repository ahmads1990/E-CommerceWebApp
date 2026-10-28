using E_CommerceWebApp.Filters;
using E_CommerceWebApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace E_CommerceWebApp.Controllers
{
    [Authorize]
    [UserCartFilter]
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly ILogger<CartController> _logger;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public CartController(ICartService cartService, ILogger<CartController> logger, IStringLocalizer<SharedResource> localizer)
        {
            _cartService = cartService;
            _logger = logger;
            _localizer = localizer;
        }

        public async Task<IActionResult> Index(int cartId)
        {
            var userCart = await _cartService.GetCartAsync(cartId);
            if (userCart == null)
                return NotFound();

            return View(userCart);
        }

        // for product card (Add to cart via AJAX)
        [HttpPost]
        public async Task<IActionResult> UpdateCartItem(int id, int cartId)
        {
            var added = await _cartService.AddProductToCartAsync(cartId, id);
            if (!added)
            {
                _logger.LogWarning("Adding product {ProductId} to cart {CartId} failed: product not found or invalid cart", id, cartId);
                return BadRequest(new { success = false, message = _localizer["Product could not be added to cart."].Value });
            }

            int cartCount = await _cartService.GetCartItemCountAsync(cartId);
            return Json(new { success = true, cartCount });
        }

        // update item amount
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCartItemAmount(int itemID, int amount, int cartId)
        {
            bool updated = await _cartService.UpdateItemQuantityAsync(cartId, itemID, amount);
            if (!updated)
                return NotFound();

            TempData["Notice"] = _localizer["Cart updated."].Value;
            return RedirectToAction(nameof(Index));
        }

        // remove item
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveCartItem(int id, int cartId)
        {
            bool removed = await _cartService.RemoveItemAsync(cartId, id);
            if (!removed)
                return NotFound();

            TempData["Notice"] = _localizer["Item removed from cart."].Value;
            return RedirectToAction(nameof(Index));
        }
    }
}
