using ABCRetailers.Services.Interfaces;
using ABCRetailers.Models;
using Microsoft.AspNetCore.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Linq;

namespace ABCRetailers.Services.Implementations
{
    public class FunctionsApiClient : IFunctionsApi
    {
        private readonly HttpClient _http;
        private readonly IDataStorageService _storage;
        private static readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web);

        private List<Customer> _customers = new();
        private List<Product> _products = new();
        private List<Order> _orders = new();
        private bool _isInitialized = false;

        public FunctionsApiClient(HttpClient http, IDataStorageService storage)
        {
            _http = http;
            _storage = storage;
            _ = InitializeAsync();
        }

        private async Task InitializeAsync()
        {
            if (!_isInitialized)
            {
                _customers = await _storage.LoadDataAsync<List<Customer>>("customers") ?? new List<Customer>();
                _products = await _storage.LoadDataAsync<List<Product>>("products") ?? new List<Product>();
                _orders = await _storage.LoadDataAsync<List<Order>>("orders") ?? new List<Order>();

                if (!_customers.Any())
                {
                    _customers.AddRange(GetSampleCustomers());
                    await SaveCustomersAsync();
                }

                if (!_products.Any())
                {
                    _products.AddRange(GetSampleProducts());
                    await SaveProductsAsync();
                }

                if (!_orders.Any())
                {
                    _orders.AddRange(GetSampleOrders());
                    await SaveOrdersAsync();
                }

                _isInitialized = true;
            }
        }

        private async Task SaveCustomersAsync() => await _storage.SaveDataAsync("customers", _customers);
        private async Task SaveProductsAsync() => await _storage.SaveDataAsync("products", _products);
        private async Task SaveOrdersAsync() => await _storage.SaveDataAsync("orders", _orders);

        private List<Customer> GetSampleCustomers() => new()
        {
            new Customer { CustomerId = "1", Name = "John", Surname = "Doe", Username = "johndoe", Email = "john.doe@email.com", ShippingAddress = "123 Main St, City, State" },
            new Customer { CustomerId = "2", Name = "Jane", Surname = "Smith", Username = "janesmith", Email = "jane.smith@email.com", ShippingAddress = "456 Oak Ave, City, State" }
        };

        private List<Product> GetSampleProducts() => new()
        {
            new Product { ProductId = 1, Name = "Laptop", Description = "High-performance laptop", Price = 999.99m, StockQuantity = 10, ImageUrl = "/images/laptop.jpg" },
            new Product { ProductId = 2, Name = "Smartphone", Description = "Latest smartphone", Price = 699.99m, StockQuantity = 25, ImageUrl = "/images/phone.jpg" }
        };

        private List<Order> GetSampleOrders() => new()
        {
            new Order { OrderId = "1", CustomerId = "1", ProductId = 1, ProductName = "Laptop", Username = "johndoe", Quantity = 1, UnitPrice = 999.99m, TotalPrice = 999.99m, OrderDate = DateTime.Now.AddDays(-5), Status = "Completed" }
        };

        // Helper methods
        private static HttpContent JsonBody(object obj) => new StringContent(JsonSerializer.Serialize(obj, _json), Encoding.UTF8, "application/json");

        private async Task<T> TryApiCall<T>(Func<Task<T>> apiCall, Func<Task<T>> fallback)
        {
            try { return await apiCall(); }
            catch { return await fallback(); }
        }

        // Customer methods
        public async Task<List<Customer>> GetCustomersAsync()
        {
            await InitializeAsync();
            return await TryApiCall<List<Customer>>(
                async () => await GetFromApiAsync<List<Customer>>("customers"),
                async () => _customers);
        }

        public async Task<Customer?> GetCustomerByIdAsync(string id)
        {
            await InitializeAsync();
            return await TryApiCall<Customer?>(
                async () => await GetFromApiAsync<Customer>($"customers/{id}"),
                async () => _customers.FirstOrDefault(c => c.CustomerId == id));
        }

        public async Task<Customer> CreateCustomerAsync(Customer customer)
        {
            await InitializeAsync();
            return await TryApiCall<Customer>(
                async () => await PostToApiAsync<Customer>("customers", customer),
                async () => {
                    var maxId = _customers.Count > 0 ? _customers.Max(cust => int.Parse(cust.CustomerId)) : 0;
                    customer.CustomerId = (maxId + 1).ToString();
                    _customers.Add(customer);
                    await SaveCustomersAsync();
                    return customer;
                });
        }

        public async Task<Customer> UpdateCustomerAsync(string id, Customer customer)
        {
            await InitializeAsync();
            return await TryApiCall<Customer>(
                async () => await PutToApiAsync<Customer>($"customers/{id}", customer),
                async () => {
                    var existing = _customers.FirstOrDefault(cust => cust.CustomerId == id);
                    if (existing != null)
                    {
                        existing.Name = customer.Name;
                        existing.Surname = customer.Surname;
                        existing.Username = customer.Username;
                        existing.Email = customer.Email;
                        existing.ShippingAddress = customer.ShippingAddress;
                        await SaveCustomersAsync();
                    }
                    return existing ?? customer;
                });
        }

        public async Task DeleteCustomerAsync(string id)
        {
            await InitializeAsync();
            try { await _http.DeleteAsync($"customers/{id}"); }
            catch
            {
                var customer = _customers.FirstOrDefault(c => c.CustomerId == id);
                if (customer != null) { _customers.Remove(customer); await SaveCustomersAsync(); }
            }
        }

        // Product methods
        public async Task<List<Product>> GetProductsAsync()
        {
            await InitializeAsync();
            return await TryApiCall<List<Product>>(
                async () => await GetFromApiAsync<List<Product>>("products"),
                async () => _products);
        }

        public async Task<Product?> GetProductByIdAsync(string id)
        {
            await InitializeAsync();
            if (!int.TryParse(id, out int productId))
                return null;

            return await TryApiCall<Product?>(
                async () => await GetFromApiAsync<Product>($"products/{id}"),
                async () => _products.FirstOrDefault(p => p.ProductId == productId)); // Fixed: compare int to int
        }

        public async Task<Product> CreateProductAsync(Product product, IFormFile? imageFile = null)
        {
            await InitializeAsync();
            return await TryApiCall<Product>(
                async () => await PostToApiAsync<Product>("products", product),
                async () => {
                    var maxId = _products.Count > 0 ? _products.Max(prod => prod.ProductId) : 0;
                    product.ProductId = maxId + 1; // Direct int assignment
                    _products.Add(product);
                    await SaveProductsAsync();
                    return product;
                });
        }

        public async Task<Product> UpdateProductAsync(string id, Product product, IFormFile? imageFile = null)
        {
            await InitializeAsync();
            if (!int.TryParse(id, out int productId))
                throw new ArgumentException("Invalid product ID");

            return await TryApiCall<Product>(
                async () => await PutToApiAsync<Product>($"products/{id}", product),
                async () => {
                    var existing = _products.FirstOrDefault(prod => prod.ProductId == productId); // Fixed: compare int to int
                    if (existing != null)
                    {
                        existing.Name = product.Name;
                        existing.Description = product.Description;
                        existing.Price = product.Price;
                        existing.StockQuantity = product.StockQuantity;
                        existing.ImageUrl = product.ImageUrl;
                        await SaveProductsAsync();
                    }
                    return existing ?? product;
                });
        }

        public async Task DeleteProductAsync(string id)
        {
            await InitializeAsync();
            try { await _http.DeleteAsync($"products/{id}"); }
            catch
            {
                if (int.TryParse(id, out int productId))
                {
                    var product = _products.FirstOrDefault(p => p.ProductId == productId); // Fixed: compare int to int
                    if (product != null) { _products.Remove(product); await SaveProductsAsync(); }
                }
            }
        }

        // Order methods
        public async Task<List<Order>> GetOrdersAsync()
        {
            await InitializeAsync();
            return await TryApiCall<List<Order>>(
                async () => await GetFromApiAsync<List<Order>>("orders"),
                async () => _orders);
        }

        public async Task<Order?> GetOrderByIdAsync(string id)
        {
            await InitializeAsync();
            return await TryApiCall<Order?>(
                async () => await GetFromApiAsync<Order>($"orders/{id}"),
                async () => _orders.FirstOrDefault(o => o.OrderId == id));
        }

        public async Task<Order> CreateOrderAsync(OrderCreateRequest request)
        {
            await InitializeAsync();
            return await TryApiCall<Order>(
                async () => await PostToApiAsync<Order>("orders", request),
                async () => {
                    if (!int.TryParse(request.ProductId, out int productId))
                        throw new ArgumentException("Invalid product ID");

                    var product = _products.FirstOrDefault(p => p.ProductId == productId);
                    var customer = _customers.FirstOrDefault(c => c.CustomerId == request.CustomerId);

                    var order = new Order
                    {
                        OrderId = Guid.NewGuid().ToString(),
                        CustomerId = request.CustomerId,
                        ProductId = productId,
                        ProductName = product?.Name ?? "Unknown Product",
                        Username = customer?.Username ?? "Unknown User",
                        Quantity = request.Quantity,
                        UnitPrice = product?.Price ?? 0,
                        TotalPrice = (product?.Price ?? 0) * request.Quantity,
                        OrderDate = request.OrderDate ?? DateTime.Now,
                        Status = "Submitted"
                    };
                    _orders.Add(order);
                    await SaveOrdersAsync();
                    return order;
                });
        }

        // Add this method for 3-parameter compatibility
        public async Task<Order> CreateOrderAsync(string customerId, string productId, int quantity)
        {
            var request = new OrderCreateRequest
            {
                CustomerId = customerId,
                ProductId = productId,
                Quantity = quantity,
                OrderDate = DateTime.Now
            };
            return await CreateOrderAsync(request);
        }

        // API helper methods
        private async Task<T> GetFromApiAsync<T>(string endpoint)
        {
            var response = await _http.GetAsync(endpoint);
            response.EnsureSuccessStatusCode();
            var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<T>(stream, _json) ?? throw new Exception("Null response");
        }

        private async Task<T> PostToApiAsync<T>(string endpoint, object data)
        {
            var response = await _http.PostAsync(endpoint, JsonBody(data));
            response.EnsureSuccessStatusCode();
            var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<T>(stream, _json) ?? throw new Exception("Null response");
        }

        private async Task<T> PutToApiAsync<T>(string endpoint, object data)
        {
            var response = await _http.PutAsync(endpoint, JsonBody(data));
            response.EnsureSuccessStatusCode();
            var stream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<T>(stream, _json) ?? throw new Exception("Null response");
        }

        // Other required interface methods
        public Task<Order> UpdateOrderAsync(string id, OrderUpdateRequest request)
        {
            throw new NotImplementedException();
        }

        public Task UpdateOrderStatusAsync(string id, string status)
        {
            throw new NotImplementedException();
        }

        public Task DeleteOrderAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> CustomerExistsAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ProductExistsAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> OrderExistsAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task<int> GetCustomerCountAsync()
        {
            throw new NotImplementedException();
        }

        public Task<int> GetProductCountAsync()
        {
            throw new NotImplementedException();
        }

        public Task<int> GetOrderCountAsync()
        {
            throw new NotImplementedException();
        }

        public Task<string> UploadProofOfPaymentAsync(IFormFile file, string orderId, string customerName)
        {
            throw new NotImplementedException();
        }

        public Task<Order> CreateOrderAsync(Models.OrderCreateRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<Order> UpdateOrderAsync(string id, Models.OrderUpdateRequest request)
        {
            throw new NotImplementedException();
        }
    }

    // Request models
    public class OrderCreateRequest
    {
        public string CustomerId { get; set; } = string.Empty;
        public string ProductId { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public DateTime? OrderDate { get; set; }
    }

    public class OrderUpdateRequest
    {
        public string? CustomerId { get; set; }
        public string? ProductId { get; set; }
        public int? Quantity { get; set; }
        public string? Status { get; set; }
    }

    internal static class HttpClientPatchExtensions
    {
        public static Task<HttpResponseMessage> PatchAsync(this HttpClient client, string requestUri, HttpContent content)
            => client.SendAsync(new HttpRequestMessage(HttpMethod.Patch, requestUri) { Content = content });
    }
}