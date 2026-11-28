using E_CommerceWebApp.Models;
using E_CommerceWebApp.ViewModel;

namespace E_CommerceWebApp.Services.Interfaces
{
    public record OrderResult(bool Success, string? ErrorMessage = null, Order? Order = null);

    public interface IOrderService
    {
        Task<CheckoutViewModel?> PrepareCheckoutAsync(string userId, int cartId);
        Task<OrderResult> PlaceOrderAsync(string userId, int cartId, CheckoutViewModel model);
        Task<Order?> GetOrderDetailsForUserAsync(int orderId, string userId);
        Task<IEnumerable<Order>> GetUserOrdersAsync(string userId);
        Task<IEnumerable<Order>> GetAdminOrdersAsync(OrderStatus? status = null);
        Task<Order?> GetAdminOrderDetailsAsync(int orderId);
        Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus status);
    }
}
