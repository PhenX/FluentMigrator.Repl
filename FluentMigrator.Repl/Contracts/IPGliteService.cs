using System.Data;
using System.Threading.Tasks;

namespace FluentMigrator.Repl.Contracts
{
    public interface IPGliteService
    {
        Task InitializeAsync();
        Task<bool> ExecuteNonQueryAsync(string sql, object?[]? parameters = null);
        Task<T?> ExecuteScalarAsync<T>(string sql, object?[]? parameters = null);
        Task<DataTable> ExecuteQueryAsync(string sql, object?[]? parameters = null);
        Task<IDbConnection> GetConnectionAsync();
    }
}