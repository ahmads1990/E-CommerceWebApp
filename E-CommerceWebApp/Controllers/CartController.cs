using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceWebApp.Controllers
{
    [Authorize]
    [UserCartFilter]
    public class CartController : Controller
    {
        private readonly ICartRepo _cartRepo;
        private readonly ILogger<CartController> _logger;
        private const int maxAmount = 99;

        public CartController(ICartRepo cartRepo, ILogger<CartController> logger)
        {
            _cartRepo = cartRepo;
            _logger = logger;
        }

        public IActionResult Index(int cartId)
        {
            // get user cart
            var userCart = _cartRepo.GetCompleteUserCart(cartId);

            return View(userCart);
        }
        // for product card
        [HttpPost]
        public IActionResult UpdateCartItem(int id, int cartId)
        {
            bool success = true;
            try
            {
                _cartRepo.AddOrUpdateCartItem(cartId, id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Adding product {ProductId} to cart {CartId} failed", id, cartId);
                success = false;
            }
            return Json(new { success });
        }
        // update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateCartItemAmount(int itemID, int amount, int cartId)
        {
            // only items in the signed-in user's own cart
            if (!OwnsItem(itemID, cartId))
                return NotFound();

            _cartRepo.UpdateCartItemAmount(itemID, Math.Clamp(amount, 1, maxAmount));
            return RedirectToAction(nameof(Index));
        }
        // delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveCartItem(int id, int cartId)
        {
            if (!OwnsItem(id, cartId))
                return NotFound();

            _cartRepo.RemoveCartItem(id);
            return RedirectToAction(nameof(Index));
        }

        private bool OwnsItem(int itemId, int cartId) =>
            _cartRepo.GetCartItemByID(itemId)?.CartID == cartId;
    }
}
