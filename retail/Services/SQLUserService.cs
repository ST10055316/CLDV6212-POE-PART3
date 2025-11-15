using ABCRetailers.Services.Interfaces;
using Microsoft.Data.SqlClient;

namespace ABCRetailers.Services.Implementations
{
    public class SQLUserService : ISQLUserService
    {
        private readonly ISQLDatabaseService _databaseService;

        public SQLUserService(ISQLDatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        public async Task<bool> ValidateUserAsync(string username, string password)
        {
            var sql = @"
                SELECT PasswordHash 
                FROM Users 
                WHERE Username = @Username OR Email = @Username";

            var result = await _databaseService.ExecuteScalarAsync(sql,
                new SqlParameter("@Username", username));

            if (result == null) return false;

            // In a real application, you would use proper password hashing
            // This is a simplified version for demonstration
            var storedHash = result.ToString();
            return VerifyPassword(password, storedHash);
        }

        public async Task<bool> CreateUserAsync(string username, string email, string passwordHash, string role)
        {
            try
            {
                var sql = @"
                    INSERT INTO Users (Username, Email, PasswordHash, Role, CreatedAt)
                    VALUES (@Username, @Email, @PasswordHash, @Role, GETDATE())";

                var affectedRows = await _databaseService.ExecuteNonQueryAsync(sql,
                    new SqlParameter("@Username", username),
                    new SqlParameter("@Email", email),
                    new SqlParameter("@PasswordHash", passwordHash),
                    new SqlParameter("@Role", role));

                return affectedRows > 0;
            }
            catch (SqlException ex) when (ex.Number == 2627) // Unique constraint violation
            {
                return false;
            }
        }

        public async Task<string> GetUserRoleAsync(string username)
        {
            var sql = @"
                SELECT Role 
                FROM Users 
                WHERE Username = @Username OR Email = @Username";

            var result = await _databaseService.ExecuteScalarAsync(sql,
                new SqlParameter("@Username", username));

            return result?.ToString() ?? "Customer";
        }

        public async Task<bool> UserExistsAsync(string username)
        {
            var sql = @"
                SELECT COUNT(*) 
                FROM Users 
                WHERE Username = @Username OR Email = @Username";

            var result = await _databaseService.ExecuteScalarAsync(sql,
                new SqlParameter("@Username", username));

            return Convert.ToInt32(result) > 0;
        }

        private bool VerifyPassword(string password, string storedHash)
        {
            // Simplified password verification
            // In production, use proper password hashing like BCrypt or ASP.NET Identity PasswordHasher
            return storedHash.Contains(password); // This is just for demonstration
        }
    }
}