using ABCRetailers.Models;
using ABCRetailers.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ABCRetailers.Services.Implementations
{
    public class SQLCartService : ISQLCartService
    {
        private readonly ApplicationDbContext _context;

        public SQLCartService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<CartItem>> GetCartItemsAsync(string username)
        {
            var user = await _context.Customers.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null) return new List<CartItem>();

            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == user.CustomerId);

            return cart?.CartItems.ToList() ?? new List<CartItem>();
        }

        public async Task AddToCartAsync(string username, int productId, int quantity) // Changed to int
        {
            var user = await _context.Customers.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null) throw new ArgumentException("User not found");

            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == user.CustomerId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = user.CustomerId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            var existingItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId); // Fixed: direct int comparison
            var product = await _context.Products.FindAsync(productId);

            if (product == null)
                throw new ArgumentException("Product not found");

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                existingItem.UnitPrice = (decimal)product.Price;
            }
            else
            {
                var cartItem = new CartItem
                {
                    CartId = cart.CartId,
                    ProductId = productId, // Direct assignment
                    Quantity = quantity,
                    UnitPrice = (decimal)product.Price,
                    AddedAt = DateTime.UtcNow
                };
                _context.CartItems.Add(cartItem);
            }

            cart.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        public async Task UpdateCartItemAsync(string username, int productId, int quantity) // Changed to int
        {
            if (quantity <= 0)
            {
                await RemoveFromCartAsync(username, productId);
                return;
            }

            var user = await _context.Customers.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null) throw new ArgumentException("User not found");

            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == user.CustomerId);

            if (cart != null)
            {
                var cartItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId); // Fixed: direct int comparison
                if (cartItem != null)
                {
                    cartItem.Quantity = quantity;
                    cart.UpdatedAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }
            }
        }

        public async Task RemoveFromCartAsync(string username, int productId) // Changed to int
        {
            var user = await _context.Customers.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null) throw new ArgumentException("User not found");

            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == user.CustomerId);

            if (cart != null)
            {
                var cartItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId); // Fixed: direct int comparison
                if (cartItem != null)
                {
                    _context.CartItems.Remove(cartItem);
                    cart.UpdatedAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }
            }
        }

        public async Task ClearCartAsync(string username)
        {
            var user = await _context.Customers.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null) throw new ArgumentException("User not found");

            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == user.CustomerId);

            if (cart != null)
            {
                _context.CartItems.RemoveRange(cart.CartItems);
                cart.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> GetCartItemCountAsync(string username)
        {
            var user = await _context.Customers.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null) return 0;

            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == user.CustomerId);

            return cart?.CartItems.Sum(ci => ci.Quantity) ?? 0;
        }

        public async Task<decimal> GetCartTotalAsync(string username)
        {
            var user = await _context.Customers.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null) return 0;

            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == user.CustomerId);

            if (cart == null) return 0;

            return cart.CartItems.Sum(ci => ci.Quantity * ci.UnitPrice); // Fixed: direct decimal calculation
        }

        public Task AddToCartAsync(string username, string productId, int quantity)
        {
            throw new NotImplementedException();
        }

        public Task UpdateCartItemAsync(string username, string productId, int quantity)
        {
            throw new NotImplementedException();
        }

        public Task RemoveFromCartAsync(string username, string productId)
        {
            throw new NotImplementedException();
        }
    }
}