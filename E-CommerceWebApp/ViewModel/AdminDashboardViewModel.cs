using E_CommerceWebApp.Models;

namespace E_CommerceWebApp.ViewModel
{
    public class TopProductStat
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = "";
        public string CategoryName { get; set; } = "";
        public string CategoryColor { get; set; } = "ume";
        public bool HasPhoto { get; set; }
        public int UnitsSold { get; set; }
        public decimal Revenue { get; set; }
    }

    public class AdminDashboardViewModel
    {
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public int WaitingOrders { get; set; }
        public int ConfirmingOrders { get; set; }
        public int ShippingOrders { get; set; }
        public int DeliveredOrders { get; set; }
        public int CancelledOrders { get; set; }
        public int TotalProducts { get; set; }
        public int OutOfStockCount { get; set; }
        public int LowStockCount { get; set; }
        public List<TopProductStat> TopProducts { get; set; } = new();
        public List<Product> LowStockProducts { get; set; } = new();
        public List<Order> RecentOrders { get; set; } = new();
    }
}

