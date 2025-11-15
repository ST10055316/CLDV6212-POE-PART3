using ABCRetailers.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace ABCRetailers.Services.Interfaces
{
    public interface IProductService
    {
        Task<List<Product>> GetAllProductsAsync();
        Task<Product?> GetProductByIdAsync(string id);
        Task<Product> CreateProductAsync(Product product, IFormFile? imageFile);
        Task<Product> UpdateProductAsync(string id, Product product, IFormFile? imageFile);
        Task DeleteProductAsync(string id);
        Task<List<Product>> GetFeaturedProductsAsync(int count = 5);
        Task<int> GetProductCountAsync();
    }
}