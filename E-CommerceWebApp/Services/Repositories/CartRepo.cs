using E_CommerceWebApp.Models;
using E_CommerceWebApp.Services.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceWebApp.Services.Repositories
{
    // This class is responsible for creating a cart and managing cartItems inside the cart asynchronously
    public class CartRepo : ICartRepo
    {
        private readonly ApplicationDBContext _dbContext;

        public CartRepo(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Cart?> GetUserCartAsync(string userID)
        {
            return await _dbContext.Carts.FirstOrDefaultAsync(c => c.UserId == userID);
        }

        public async Task<Cart> CreateUserCartAsync(string userID)
        {
            // checks if the user already has a cart; if so, return it
            var existing = await GetUserCartAsync(userID);
            if (existing != null)
                return existing;

            var newCart = new Cart
            {
                UserId = userID,
                TimeCreated = DateTime.UtcNow,
                CartItems = new List<CartItem>()
            };

            await _dbContext.Carts.AddAsync(newCart);
            await _dbContext.SaveChangesAsync();
            return newCart;
        }

        public async Task<Cart?> GetCompleteUserCartAsync(int cartId)
        {
            return await _dbContext.Carts
                .Where(c => c.Id == cartId)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                        .ThenInclude(p => p.Category)
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                        .ThenInclude(p => p.Prefecture)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> ClearCartItemsAsync(int cartId)
        {
            if (cartId < 1)
                return false;

            var items = await _dbContext.CartItems.Where(ci => ci.CartID == cartId).ToListAsync();
            if (items.Count == 0)
                return true;

            _dbContext.CartItems.RemoveRange(items);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<CartItem>> GetAllCartItemsAsync(int cartId)
        {
            return await _dbContext.CartItems
                .Where(ci => ci.CartID == cartId)
                .Include(p => p.Product)
                .ToListAsync();
        }

        public async Task<int> GetCartItemCountAsync(int cartId)
        {
            if (cartId < 1)
                return 0;

            return await _dbContext.CartItems
                .Where(ci => ci.CartID == cartId)
                .SumAsync(ci => ci.Amount);
        }

        public async Task<CartItem?> GetCartItemByIDAsync(int itemId)
        {
            return await _dbContext.CartItems.FirstOrDefaultAsync(i => i.ID == itemId);
        }

        public async Task AddOrUpdateCartItemAsync(int cartId, int productID)
        {
            var existingCartItem = await _dbContext.CartItems
                .FirstOrDefaultAsync(i => i.ProductID == productID && i.CartID == cartId);

            if (existingCartItem == null)
            {
                await _dbContext.CartItems.AddAsync(new CartItem
                {
                    ProductID = productID,
                    Amount = 1,
                    CartID = cartId,
                });
            }
            else
            {
                existingCartItem.Amount += 1;
            }

            await _dbContext.SaveChangesAsync();
        }

        public async Task<bool> UpdateCartItemAmountAsync(int cartItemID, int amount)
        {
            var existingCartItem = await GetCartItemByIDAsync(cartItemID);
            if (existingCartItem != null && amount >= 1)
            {
                existingCartItem.Amount = amount;
                _dbContext.CartItems.Update(existingCartItem);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> RemoveCartItemAsync(int cartItemID)
        {
            var existingCartItem = await GetCartItemByIDAsync(cartItemID);
            if (existingCartItem != null)
            {
                _dbContext.CartItems.Remove(existingCartItem);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}