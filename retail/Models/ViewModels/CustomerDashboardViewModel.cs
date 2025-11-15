using ABCRetailers.Models;

namespace ABCRetailers.ViewModels
{
    public class CustomerDashboardViewModel
    {
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int CartItemCount { get; set; }
        public List<Order> RecentOrders { get; set; } = new List<Order>();
        public List<Product> RecommendedProducts { get; set; } = new List<Product>();
    }
}