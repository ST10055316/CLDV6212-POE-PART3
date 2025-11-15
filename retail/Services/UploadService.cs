using ABCRetailers.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace ABCRetailers.Services.Implementations
{
    public class UploadService : IUploadService
    {
        private readonly IFunctionsApi _functionsApi;

        public UploadService(IFunctionsApi functionsApi)
        {
            _functionsApi = functionsApi;
        }

        public async Task<string> UploadProofOfPaymentAsync(IFormFile file, string? orderId, string? customerName)
        {
            return await _functionsApi.UploadProofOfPaymentAsync(file, orderId, customerName);
        }

        public async Task<string> UploadProductImageAsync(IFormFile imageFile)
        {
            // For now, reuse the proof of payment upload
            // In a real implementation, you might have a separate endpoint for product images
            return await _functionsApi.UploadProofOfPaymentAsync(imageFile, null, null);
        }

        public async Task<bool> DeleteFileAsync(string fileUrl)
        {
            // Implementation for deleting files would go here
            // This would require additional API endpoints in your Azure Functions
            await Task.CompletedTask;
            return true;
        }
    }
}