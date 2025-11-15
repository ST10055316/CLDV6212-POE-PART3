namespace ABCRetailers.Services.Interfaces
{
    public interface ISQLUserService
    {
        Task<bool> ValidateUserAsync(string username, string password);
        Task<bool> CreateUserAsync(string username, string email, string passwordHash, string role);
        Task<string> GetUserRoleAsync(string username);
        Task<bool> UserExistsAsync(string username);
    }
}