using ABCRetailers.Services.Interfaces;
using ABCRetailers.Models;
using Microsoft.EntityFrameworkCore;

namespace ABCRetailers.Services.Implementations
{
    public class CartService : ICartService
    {
        private readonly ApplicationDbContext _context;
        private readonly IOrderService _orderService;

        public CartService(ApplicationDbContext context, IOrderService orderService)
        {
            _context = context;
            _orderService = orderService;
        }

        public async Task<Cart> GetCartAsync(string userId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            return cart;
        }

        public async Task AddToCartAsync(string userId, int productId, int quantity)
        {
            var cart = await GetCartAsync(userId);
            var cartItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);

            if (cartItem != null)
            {
                cartItem.Quantity += quantity;
            }
            else
            {
                var product = await _context.Products.FindAsync(productId);
                if (product != null)
                {
                    cartItem = new CartItem
                    {
                        CartId = cart.CartId,
                        ProductId = productId,
                        Quantity = quantity,
                        UnitPrice = (decimal)product.Price
                    };
                    _context.CartItems.Add(cartItem);
                }
            }

            cart.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
        }

        public async Task UpdateCartItemAsync(string userId, int productId, int quantity)
        {
            var cart = await GetCartAsync(userId);
            var cartItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);

            if (cartItem != null)
            {
                if (quantity <= 0)
                {
                    await RemoveFromCartAsync(userId, productId);
                }
                else
                {
                    cartItem.Quantity = quantity;
                    cart.UpdatedAt = DateTime.Now;
                    await _context.SaveChangesAsync();
                }
            }
        }

        public async Task RemoveFromCartAsync(string userId, int productId)
        {
            var cart = await GetCartAsync(userId);
            var cartItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);

            if (cartItem != null)
            {
                _context.CartItems.Remove(cartItem);
                cart.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }

        public async Task ClearCartAsync(string userId)
        {
            var cart = await GetCartAsync(userId);
            var cartItems = _context.CartItems.Where(ci => ci.CartId == cart.CartId);
            _context.CartItems.RemoveRange(cartItems);
            cart.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
        }

        public async Task<int> GetCartItemCountAsync(string userId)
        {
            var cart = await GetCartAsync(userId);
            return cart.TotalItems;
        }

        public async Task<decimal> GetCartTotalAsync(string userId)
        {
            var cart = await GetCartAsync(userId);
            return cart.TotalPrice;
        }

        public async Task<Order> CheckoutAsync(string userId, string shippingAddress)
        {
            var cart = await GetCartAsync(userId);

            if (!cart.CartItems.Any())
                throw new InvalidOperationException("Cart is empty");

            Order lastOrder = null;

            // Create orders from cart items
            foreach (var cartItem in cart.CartItems)
            {
                // Convert productId to string for the order service
                string productIdString = cartItem.ProductId.ToString();

                // Use the method that matches the IOrderService interface
                lastOrder = await _orderService.CreateOrderAsync(userId, productIdString, cartItem.Quantity);
            }

            // Clear cart after successful checkout
            await ClearCartAsync(userId);

            return lastOrder ?? throw new InvalidOperationException("Failed to create order");
        }

        public Task AddToCartAsync(string userId, string productId, int quantity)
        {
            throw new NotImplementedException();
        }

        public Task UpdateCartItemAsync(string userId, string productId, int quantity)
        {
            throw new NotImplementedException();
        }

        public Task RemoveFromCartAsync(string userId, string productId)
        {
            throw new NotImplementedException();
        }

        // Remove these conflicting methods - they don't belong in the interface
        // public Task AddToCartAsync(string userId, string productId, int quantity)
        // {
        //     throw new NotImplementedException();
        // }
        // 
        // public Task UpdateCartItemAsync(string userId, string productId, int quantity)
        // {
        //     throw new NotImplementedException();
        // }
        // 
        // public Task RemoveFromCartAsync(string userId, string productId)
        // {
        //     throw new NotImplementedException();
        // }
    }
}