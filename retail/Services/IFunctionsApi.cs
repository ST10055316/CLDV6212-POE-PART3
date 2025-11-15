using ABCRetailers.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace ABCRetailers.Services.Interfaces
{
    public interface IFunctionsApi
    {
        // Customers
        Task<List<Customer>> GetCustomersAsync();
        Task<Customer?> GetCustomerByIdAsync(string id);
        Task<Customer> CreateCustomerAsync(Customer customer);
        Task<Customer> UpdateCustomerAsync(string id, Customer customer);
        Task DeleteCustomerAsync(string id);

        // Products
        Task<List<Product>> GetProductsAsync();
        Task<Product?> GetProductByIdAsync(string id);
        Task<Product> CreateProductAsync(Product product, IFormFile? imageFile = null);
        Task<Product> UpdateProductAsync(string id, Product product, IFormFile? imageFile = null);
        Task DeleteProductAsync(string id);

        // Orders
        Task<List<Order>> GetOrdersAsync();
        Task<Order?> GetOrderByIdAsync(string id);
        Task<Order> CreateOrderAsync(OrderCreateRequest request);
        Task<Order> CreateOrderAsync(string customerId, string productId, int quantity); // Add this overload
        Task<Order> UpdateOrderAsync(string id, OrderUpdateRequest request);
        Task UpdateOrderStatusAsync(string id, string status);
        Task DeleteOrderAsync(string id);

        // Uploads
        Task<string> UploadProofOfPaymentAsync(IFormFile file, string orderId, string customerName);

        // Additional utility methods
        Task<bool> CustomerExistsAsync(string id);
        Task<bool> ProductExistsAsync(string id);
        Task<bool> OrderExistsAsync(string id);
        Task<int> GetCustomerCountAsync();
        Task<int> GetProductCountAsync();
        Task<int> GetOrderCountAsync();
    }
}