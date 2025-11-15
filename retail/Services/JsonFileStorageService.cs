using ABCRetailers.Services.Interfaces;
using System.Text.Json;

namespace ABCRetailers.Services.Implementations
{
    public class JsonFileStorageService : IDataStorageService
    {
        private readonly string _storagePath;
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };

        public JsonFileStorageService(IWebHostEnvironment environment)
        {
            _storagePath = Path.Combine(environment.ContentRootPath, "App_Data");

            // Ensure directory exists
            if (!Directory.Exists(_storagePath))
            {
                Directory.CreateDirectory(_storagePath);
            }
        }

        public async Task<T?> LoadDataAsync<T>(string key) where T : class
        {
            try
            {
                var filePath = Path.Combine(_storagePath, $"{key}.json");
                if (!File.Exists(filePath))
                    return default(T);

                var json = await File.ReadAllTextAsync(filePath);
                return JsonSerializer.Deserialize<T>(json, _jsonOptions);
            }
            catch (Exception)
            {
                return default(T);
            }
        }

        public async Task SaveDataAsync<T>(string key, T data) where T : class
        {
            try
            {
                var filePath = Path.Combine(_storagePath, $"{key}.json");
                var json = JsonSerializer.Serialize(data, _jsonOptions);
                await File.WriteAllTextAsync(filePath, json);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to save data for key '{key}': {ex.Message}", ex);
            }
        }
    }
}