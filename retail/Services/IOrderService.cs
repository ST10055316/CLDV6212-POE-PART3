using ABCRetailers.Models;

namespace ABCRetailers.Services.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<Order>> GetAllOrdersAsync();
        Task<Order?> GetOrderByIdAsync(string orderId);
        Task<Order> CreateOrderAsync(Order order);
        Task<Order> CreateOrderAsync(string customerId, string productId, int quantity);
        Task<Order> UpdateOrderAsync(Order order);
        Task<bool> DeleteOrderAsync(string orderId);
        Task<int> GetOrderCountAsync();
        Task UpdateOrderStatusAsync(string orderId, string status);
        Task<List<Customer>> GetCustomersForDropdownAsync();
        Task<List<Product>> GetProductsForDropdownAsync();

        // Remove the conflicting method - only keep one CreateOrderAsync with string productId
        // Task<Order> CreateOrderAsync(string userId, int productId, Order order);
    }
}