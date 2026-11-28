using E_CommerceWebApp.Models;
using E_CommerceWebApp.Services.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceWebApp.Services.Repositories
{
    public class OrderRepo : IOrderRepo
    {
        private readonly ApplicationDBContext _dbContext;

        public OrderRepo(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Order> ConfirmCartToOrderAsync(Cart cart)
        {
            foreach (var cartItem in cart.CartItems)
            {
                var product = cartItem.Product
                    ?? await _dbContext.Products.FirstOrDefaultAsync(p => p.ProductID == cartItem.ProductID);
                if (product != null)
                {
                    product.UnitsInStock = Math.Max(0, product.UnitsInStock - cartItem.Amount);
                }
            }

            var newOrder = new Order
            {
                OrderStatus = OrderStatus.Waiting,
                TimeCreated = DateTime.UtcNow,
                UserId = cart.UserId,
                OrderItems = cart.CartItems.Select(cartItem => new OrderItem
                {
                    Amount = cartItem.Amount,
                    SinglePrice = cartItem.Product?.Price ?? cartItem.SinglePrice,
                    ProductID = cartItem.ProductID,
                }).ToList()
            };

            var order = await _dbContext.Orders.AddAsync(newOrder);
            await _dbContext.SaveChangesAsync();
            return order.Entity;
        }

        public async Task<Order?> GetOrderById(int orderId)
        {
            return await _dbContext.Orders.FirstOrDefaultAsync(o => o.OrderId == orderId);
        }

        public async Task<Order?> GetOrderDetailsByIdAsync(int orderId)
        {
            return await _dbContext.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                        .ThenInclude(p => p.Category)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                        .ThenInclude(p => p.Prefecture)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);
        }

        public async Task<IEnumerable<Order>> GetOrdersWithStatusAsync(OrderStatus orderStatus)
        {
            return await _dbContext.Orders
                .Where(o => o.OrderStatus == orderStatus)
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.TimeCreated)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetUserOrdersAsync(string userId)
        {
            if (string.IsNullOrEmpty(userId)) return Enumerable.Empty<Order>();

            return await _dbContext.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.TimeCreated)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetAllOrdersAsync(OrderStatus? status = null)
        {
            var query = _dbContext.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(o => o.OrderStatus == status.Value);
            }

            return await query
                .OrderByDescending(o => o.TimeCreated)
                .ToListAsync();
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus newOrderStatus)
        {
            if (orderId < 1) return false;

            var order = await GetOrderById(orderId);
            if (order == null) return false;

            if (newOrderStatus == OrderStatus.Shipping && order.TimeConfirmed == default)
                order.TimeConfirmed = DateTime.UtcNow;

            order.OrderStatus = newOrderStatus;
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ConfirmOrderAsync(int orderId)
        {
            return await UpdateOrderStatusAsync(orderId, OrderStatus.Shipping);
        }

        public async Task<bool> CancelOrderAsync(int orderId)
        {
            return await UpdateOrderStatusAsync(orderId, OrderStatus.Cancelled);
        }
    }
}
