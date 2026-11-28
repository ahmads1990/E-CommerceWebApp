using E_CommerceWebApp.Models;

namespace E_CommerceWebApp.Services.Interfaces
{
    public interface ICartService
    {
        Task<Cart?> GetCartAsync(int cartId);
        Task<int> GetCartItemCountAsync(int cartId);
        Task<Cart> GetOrCreateUserCartAsync(string userId);
        Task<bool> AddProductToCartAsync(int cartId, int productId);
        Task<bool> UpdateItemQuantityAsync(int cartId, int cartItemId, int amount);
        Task<bool> RemoveItemAsync(int cartId, int cartItemId);
        Task<bool> ClearCartAsync(int cartId);
        Task<bool> OwnsItemAsync(int cartId, int cartItemId);
    }
}
