using E_CommerceWebApp.Models;

namespace E_CommerceWebApp.Services.Repositories.Interfaces
{
    public interface IOrderRepo
    {
        Task<Order> ConfirmCartToOrderAsync(Cart cart);
        Task<Order?> GetOrderById(int orderId);
        Task<Order?> GetOrderDetailsByIdAsync(int orderId);
        Task<IEnumerable<Order>> GetUserOrdersAsync(string userId);
        Task<IEnumerable<Order>> GetAllOrdersAsync(OrderStatus? status = null);
        Task<IEnumerable<Order>> GetOrdersWithStatusAsync(OrderStatus newOrderStatus);
        Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus orderStatus);
        Task<bool> ConfirmOrderAsync(int orderId);
        Task<bool> CancelOrderAsync(int orderId);
    }
}
