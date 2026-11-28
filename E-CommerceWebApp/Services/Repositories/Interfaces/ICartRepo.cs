using E_CommerceWebApp.Models;

namespace E_CommerceWebApp.Services.Repositories.Interfaces
{
    public interface ICartRepo
    {
        // Cart
        Task<Cart?> GetUserCartAsync(string userID);
        Task<Cart> CreateUserCartAsync(string userID);
        Task<Cart?> GetCompleteUserCartAsync(int cartId);
        Task<bool> ClearCartItemsAsync(int cartId);

        // CartItems
        Task<IEnumerable<CartItem>> GetAllCartItemsAsync(int cartId);
        Task<int> GetCartItemCountAsync(int cartId);
        Task<CartItem?> GetCartItemByIDAsync(int itemId);
        Task AddOrUpdateCartItemAsync(int cartId, int productID);
        Task<bool> UpdateCartItemAmountAsync(int cartItemID, int amount);
        Task<bool> RemoveCartItemAsync(int cartItemID);
    }
}
