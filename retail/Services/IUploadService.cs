using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace ABCRetailers.Services.Interfaces
{
    public interface IUploadService
    {
        Task<string> UploadProofOfPaymentAsync(IFormFile file, string? orderId, string? customerName);
        Task<string> UploadProductImageAsync(IFormFile imageFile);
        Task<bool> DeleteFileAsync(string fileUrl);
    }
}