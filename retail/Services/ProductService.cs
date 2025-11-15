using ABCRetailers.Services.Interfaces;
using ABCRetailers.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace ABCRetailers.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IFunctionsApi _functionsApi;

        public ProductService(IFunctionsApi functionsApi)
        {
            _functionsApi = functionsApi;
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _functionsApi.GetProductsAsync();
        }

        public async Task<Product?> GetProductByIdAsync(string id)
        {
            return await _functionsApi.GetProductByIdAsync(id); // Fixed method name
        }

        public async Task<Product> CreateProductAsync(Product product, IFormFile? imageFile)
        {
            return await _functionsApi.CreateProductAsync(product, imageFile);
        }

        public async Task<Product> UpdateProductAsync(string id, Product product, IFormFile? imageFile)
        {
            return await _functionsApi.UpdateProductAsync(id, product, imageFile);
        }

        public async Task DeleteProductAsync(string id)
        {
            await _functionsApi.DeleteProductAsync(id);
        }

        public async Task<List<Product>> GetFeaturedProductsAsync(int count = 5)
        {
            var products = await _functionsApi.GetProductsAsync();
            return products.Take(count).ToList();
        }

        public async Task<int> GetProductCountAsync()
        {
            var products = await _functionsApi.GetProductsAsync();
            return products.Count;
        }
    }
}