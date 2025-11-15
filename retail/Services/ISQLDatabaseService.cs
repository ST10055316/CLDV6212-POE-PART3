using System.Data;
using Microsoft.Data.SqlClient;

namespace ABCRetailers.Services.Interfaces
{
    public interface ISQLDatabaseService
    {
        Task<SqlConnection> GetConnectionAsync();
        Task<int> ExecuteNonQueryAsync(string sql, params SqlParameter[] parameters);
        Task<object> ExecuteScalarAsync(string sql, params SqlParameter[] parameters);
        Task<SqlDataReader> ExecuteReaderAsync(string sql, params SqlParameter[] parameters);
    }
}