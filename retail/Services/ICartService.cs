using ABCRetailers.Models;

namespace ABCRetailers.Services.Interfaces
{
    public interface ICartService
    {
        Task<Cart> GetCartAsync(string userId);
        Task AddToCartAsync(string userId, string productId, int quantity);
        Task UpdateCartItemAsync(string userId, string productId, int quantity);
        Task RemoveFromCartAsync(string userId, string productId);
        Task ClearCartAsync(string userId);
        Task<int> GetCartItemCountAsync(string userId);
        Task<decimal> GetCartTotalAsync(string userId);
        Task<Order> CheckoutAsync(string userId, string shippingAddress);
    }
}