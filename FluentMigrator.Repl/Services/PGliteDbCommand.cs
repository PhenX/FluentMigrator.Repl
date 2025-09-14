using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentMigrator.Repl.Contracts;

namespace FluentMigrator.Repl.Services;

public class PGliteDbCommand : DbCommand
{
    private readonly IPGliteService _pgliteService;

    public PGliteDbCommand(IPGliteService pgliteService)
    {
        _pgliteService = pgliteService;
    }


    public override void Cancel()
    {
    }

    protected override DbParameter CreateDbParameter()
    {
        return new PGliteParameter();
    }

    protected override DbDataReader ExecuteDbDataReader(CommandBehavior behavior)
    {
        var parameters = Parameters.Cast<PGliteParameter>().Select(p => p.Value).ToArray();

        var executeQueryAsync = _pgliteService.ExecuteQueryAsync(CommandText, parameters);

        DataTable? result = null;
        
        while (!executeQueryAsync.IsCompleted)
        {
            Thread.Sleep(50);
            result = executeQueryAsync.Result;
        }
        
        return  new DataTableReader(result);
    }

    public override int ExecuteNonQuery()
    {
        return ExecuteNonQueryAsync().Result;
    }

    public override async Task<int> ExecuteNonQueryAsync(CancellationToken cancellationToken)
    {
        var parameters = Parameters.Cast<PGliteParameter>().Select(p => p.Value).ToArray();
        return await _pgliteService.ExecuteNonQueryAsync(CommandText, parameters) ? 1 : 0;
    }

    [AllowNull] public override string CommandText { get; set; }
    public override int CommandTimeout { get; set; }
    public override CommandType CommandType { get; set; }
    public override UpdateRowSource UpdatedRowSource { get; set; }
    protected override DbConnection? DbConnection { get; set; }
    protected override DbParameterCollection DbParameterCollection { get; } = new PGliteParameterCollection();
    protected override DbTransaction? DbTransaction { get; set; }
    public override bool DesignTimeVisible { get; set; }

    public async Task<DataTable> ExecuteQueryAsync()
    {
        var parameters = Parameters.Cast<PGliteParameter>().Select(p => p.Value).ToArray();
        return await _pgliteService.ExecuteQueryAsync(CommandText, parameters);
    }

    public override object? ExecuteScalar()
    {
        return ExecuteScalarAsync<object>().Result;
    }

    public override void Prepare()
    {
    }

    public async Task<T?> ExecuteScalarAsync<T>()
    {
        var parameters = Parameters.Cast<PGliteParameter>().Select(p => p.Value).ToArray();
        return await _pgliteService.ExecuteScalarAsync<T>(CommandText, parameters);
    }
}