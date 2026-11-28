using E_CommerceWebApp.Models;
using E_CommerceWebApp.Services.Interfaces;
using E_CommerceWebApp.Services.Repositories.Interfaces;
using E_CommerceWebApp.ViewModel;

namespace E_CommerceWebApp.Services
{
    public class AdminService : IAdminService
    {
        private readonly IOrderRepo _orderRepo;
        private readonly IProductRepo _productRepo;

        public AdminService(IOrderRepo orderRepo, IProductRepo productRepo)
        {
            _orderRepo = orderRepo;
            _productRepo = productRepo;
        }

        public async Task<AdminDashboardViewModel> GetDashboardAsync()
        {
            var orders = (await _orderRepo.GetAllOrdersAsync()).ToList();
            int totalProducts = await _productRepo.GetProductCountAsync();
            var allProducts = (await _productRepo.GetFilteredProductsAsync(new ProductFilter(), 1, Math.Max(1, totalProducts))).ToList();
            var productMap = allProducts.ToDictionary(p => p.ProductID);

            var activeOrders = orders.Where(o => o.OrderStatus != OrderStatus.Cancelled).ToList();
            var activeItems = activeOrders
                .SelectMany(o => o.OrderItems ?? Enumerable.Empty<OrderItem>())
                .ToList();

            decimal totalRevenue = activeItems.Sum(i => i.SinglePrice * i.Amount);

            var topProducts = activeItems
                .GroupBy(i => i.ProductID)
                .Select(g =>
                {
                    productMap.TryGetValue(g.Key, out var prod);
                    var firstItemProd = g.First().Product ?? prod;
                    return new TopProductStat
                    {
                        ProductID = g.Key,
                        ProductName = firstItemProd?.ProductName ?? $"#{g.Key}",
                        CategoryName = prod?.Category?.CategoryName ?? firstItemProd?.Category?.CategoryName ?? "",
                        CategoryColor = prod?.Category?.Color ?? firstItemProd?.Category?.Color ?? "ume",
                        HasPhoto = (prod?.ProductImageID ?? firstItemProd?.ProductImageID) != null,
                        UnitsSold = g.Sum(x => x.Amount),
                        Revenue = g.Sum(x => x.SinglePrice * x.Amount)
                    };
                })
                .OrderByDescending(t => t.UnitsSold)
                .ThenByDescending(t => t.Revenue)
                .Take(5)
                .ToList();

            var lowStockProducts = allProducts
                .Where(p => p.UnitsInStock <= 5)
                .OrderBy(p => p.UnitsInStock)
                .ThenBy(p => p.ProductID)
                .Take(8)
                .ToList();

            return new AdminDashboardViewModel
            {
                TotalRevenue = totalRevenue,
                TotalOrders = orders.Count,
                WaitingOrders = orders.Count(o => o.OrderStatus == OrderStatus.Waiting),
                ConfirmingOrders = orders.Count(o => o.OrderStatus == OrderStatus.Confirming),
                ShippingOrders = orders.Count(o => o.OrderStatus == OrderStatus.Shipping),
                DeliveredOrders = orders.Count(o => o.OrderStatus == OrderStatus.Delivered),
                CancelledOrders = orders.Count(o => o.OrderStatus == OrderStatus.Cancelled),
                TotalProducts = totalProducts,
                OutOfStockCount = allProducts.Count(p => p.UnitsInStock <= 0),
                LowStockCount = allProducts.Count(p => p.UnitsInStock > 0 && p.UnitsInStock <= 5),
                TopProducts = topProducts,
                LowStockProducts = lowStockProducts,
                RecentOrders = orders.OrderByDescending(o => o.TimeCreated).Take(5).ToList()
            };
        }
    }
}

