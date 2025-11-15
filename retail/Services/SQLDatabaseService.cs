using ABCRetailers.Services.Interfaces;
using Microsoft.Data.SqlClient;

namespace ABCRetailers.Services.Implementations
{
    public class SQLDatabaseService : ISQLDatabaseService
    {
        private readonly string _connectionString;

        public SQLDatabaseService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<SqlConnection> GetConnectionAsync()
        {
            var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            return connection;
        }

        public async Task<int> ExecuteNonQueryAsync(string sql, params SqlParameter[] parameters)
        {
            await using var connection = await GetConnectionAsync();
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddRange(parameters);
            return await command.ExecuteNonQueryAsync();
        }

        public async Task<object> ExecuteScalarAsync(string sql, params SqlParameter[] parameters)
        {
            await using var connection = await GetConnectionAsync();
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddRange(parameters);
            return await command.ExecuteScalarAsync();
        }

        public async Task<SqlDataReader> ExecuteReaderAsync(string sql, params SqlParameter[] parameters)
        {
            var connection = await GetConnectionAsync();
            var command = new SqlCommand(sql, connection);
            command.Parameters.AddRange(parameters);
            return await command.ExecuteReaderAsync();
        }
    }
}