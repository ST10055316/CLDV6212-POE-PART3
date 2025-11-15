namespace ABCRetailers.Services.Interfaces
{
    public interface IDataStorageService
    {
        Task SaveDataAsync<T>(string key, T data) where T : class;
        Task<T?> LoadDataAsync<T>(string key) where T : class;
    }
}