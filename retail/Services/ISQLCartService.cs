using ABCRetailers.Models;

namespace ABCRetailers.Services.Interfaces
{
    public interface ISQLCartService
    {
        Task<List<CartItem>> GetCartItemsAsync(string username);
        Task AddToCartAsync(string username, string productId, int quantity);
        Task UpdateCartItemAsync(string username, string productId, int quantity);
        Task RemoveFromCartAsync(string username, string productId);
        Task ClearCartAsync(string username);
        Task<int> GetCartItemCountAsync(string username);
        Task<decimal> GetCartTotalAsync(string username);
    }
}