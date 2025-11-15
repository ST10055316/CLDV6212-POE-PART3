using ABCRetailers.Models;
using ABCRetailers.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ABCRetailers.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;

        public OrderService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Order>> GetAllOrdersAsync()
        {
            return await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Product)
                .ToListAsync();
        }

        public async Task<Order?> GetOrderByIdAsync(string orderId)
        {
            return await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Product)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);
        }

        public async Task<Order> CreateOrderAsync(Order order)
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<Order> CreateOrderAsync(string customerId, int productId, int quantity)
        {
            var customer = await _context.Customers.FindAsync(customerId);
            var product = await _context.Products.FindAsync(productId);

            if (customer == null || product == null)
                throw new ArgumentException("Customer or Product not found");

            // Convert price from cents to dollars properly
            decimal unitPrice = Convert.ToDecimal(product.Price) / 100m;
            decimal totalPrice = unitPrice * quantity;

            var order = new Order
            {
                OrderId = Guid.NewGuid().ToString(),
                CustomerId = customerId,
                ProductId = productId,
                ProductName = product.Name,
                Quantity = quantity,
                UnitPrice = (decimal)unitPrice,
                TotalPrice = (decimal)totalPrice,
                OrderDate = DateTime.Now,
                Status = "Submitted"
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<Order> UpdateOrderAsync(Order order)
        {
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task UpdateOrderStatusAsync(string orderId, string status)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order != null)
            {
                order.Status = status;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> DeleteOrderAsync(string orderId)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order != null)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<int> GetOrderCountAsync()
        {
            return await _context.Orders.CountAsync();
        }

        public async Task<List<Customer>> GetCustomersForDropdownAsync()
        {
            return await _context.Customers
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<List<Product>> GetProductsForDropdownAsync()
        {
            return await _context.Products
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public Task<Order> CreateOrderAsync(string userId, int productId, Order order)
        {
            throw new NotImplementedException();
        }

        public Task<Order> CreateOrderAsync(string customerId, string productId, int quantity)
        {
            throw new NotImplementedException();
        }
    }
}