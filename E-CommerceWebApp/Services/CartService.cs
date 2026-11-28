using E_CommerceWebApp.Models;
using E_CommerceWebApp.Services.Interfaces;
using E_CommerceWebApp.Services.Repositories.Interfaces;

namespace E_CommerceWebApp.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepo _cartRepo;
        private readonly IProductRepo _productRepo;
        private const int MaxAmount = 99;

        public CartService(ICartRepo cartRepo, IProductRepo productRepo)
        {
            _cartRepo = cartRepo;
            _productRepo = productRepo;
        }

        public async Task<Cart?> GetCartAsync(int cartId)
        {
            if (cartId < 1)
                return null;

            return await _cartRepo.GetCompleteUserCartAsync(cartId);
        }

        public async Task<int> GetCartItemCountAsync(int cartId)
        {
            if (cartId < 1)
                return 0;

            return await _cartRepo.GetCartItemCountAsync(cartId);
        }

        public async Task<Cart> GetOrCreateUserCartAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID is required", nameof(userId));

            var cart = await _cartRepo.GetUserCartAsync(userId);
            if (cart == null)
            {
                cart = await _cartRepo.CreateUserCartAsync(userId);
            }
            return cart;
        }

        public async Task<bool> AddProductToCartAsync(int cartId, int productId)
        {
            if (cartId < 1 || productId < 1)
                return false;

            var product = await _productRepo.GetProductByIDAsync(productId);
            if (product == null || product.UnitsInStock <= 0)
                return false;

            var cart = await _cartRepo.GetCompleteUserCartAsync(cartId);
            var existingItem = cart?.CartItems?.FirstOrDefault(i => i.ProductID == productId);
            if (existingItem != null && existingItem.Amount >= product.UnitsInStock)
                return false;

            await _cartRepo.AddOrUpdateCartItemAsync(cartId, productId);
            return true;
        }

        public async Task<bool> UpdateItemQuantityAsync(int cartId, int cartItemId, int amount)
        {
            var item = await _cartRepo.GetCartItemByIDAsync(cartItemId);
            if (item == null || item.CartID != cartId)
                return false;

            var product = await _productRepo.GetProductByIDAsync(item.ProductID);
            int maxAllowed = product != null && product.UnitsInStock > 0
                ? Math.Min(MaxAmount, product.UnitsInStock)
                : MaxAmount;

            int clampedAmount = Math.Clamp(amount, 1, maxAllowed);
            return await _cartRepo.UpdateCartItemAmountAsync(cartItemId, clampedAmount);
        }

        public async Task<bool> RemoveItemAsync(int cartId, int cartItemId)
        {
            if (!await OwnsItemAsync(cartId, cartItemId))
                return false;

            return await _cartRepo.RemoveCartItemAsync(cartItemId);
        }

        public async Task<bool> ClearCartAsync(int cartId)
        {
            if (cartId < 1)
                return false;

            return await _cartRepo.ClearCartItemsAsync(cartId);
        }

        public async Task<bool> OwnsItemAsync(int cartId, int cartItemId)
        {
            if (cartId < 1 || cartItemId < 1)
                return false;

            var item = await _cartRepo.GetCartItemByIDAsync(cartItemId);
            return item != null && item.CartID == cartId;
        }
    }
}
