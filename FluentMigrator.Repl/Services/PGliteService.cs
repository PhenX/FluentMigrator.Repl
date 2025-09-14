// Services/PGliteService.cs

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
using System.Text.Json;
using System.Threading.Tasks;
using FluentMigrator.Repl.Contracts;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using IDbConnection = System.Data.IDbConnection;

namespace FluentMigrator.Repl.Services;

[SupportedOSPlatform("browser")]
public partial class PGliteService : IPGliteService
{
    private readonly ILogger<PGliteService> _logger;
    private bool _initialized = false;

    public PGliteService(ILogger<PGliteService> logger)
    {
        _logger = logger;
    }
    
    
    // Marshals the returned JS string straight into C#
    [JSImport("queryJson", "PGliteInterop")]
    internal static partial Task<string> QueryJsonAsync(string sql, [JSMarshalAs<JSType.Array<JSType.Any>>] object?[]? parameters = null);
    
    public async Task InitializeAsync()
    {
        if (_initialized) return;
        
        await JSHost.ImportAsync("PGliteInterop", "/pglite-interop.js");

        _initialized = true;
    }

    public async Task<bool> ExecuteNonQueryAsync(string sql, params object?[]? parameters)
    {
        await EnsureInitialized();
        try
        {
            await QueryJsonAsync(sql, parameters);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<T?> ExecuteScalarAsync<T>(string sql, params object?[]? parameters)
    {
        await EnsureInitialized();
        var result = await QueryJsonAsync(sql, parameters);
            
        // if (result.ValueKind == JsonValueKind.Null)
        //     return default(T);

        return JsonSerializer.Deserialize<T>(result);
    }

    public async Task<DataTable> ExecuteQueryAsync(string sql, params object?[]? parameters)
    {
        await EnsureInitialized();
        var jsonResult = await QueryJsonAsync(sql);
        return ConvertJsonToDataTable(jsonResult);
    }

    public async Task<IDbConnection> GetConnectionAsync()
    {
        await EnsureInitialized();
        return new PGliteDbConnection(this);
    }

    private async Task EnsureInitialized()
    {
        if (!_initialized)
            await InitializeAsync();
    }

    private DataTable ConvertJsonToDataTable(string json)
    {
        var dataTable = new DataTable();
            
        if (string.IsNullOrEmpty(json))
            return dataTable;

        var rows = JsonSerializer.Deserialize<Dictionary<string, object>[]>(json)!;
            
        _logger.LogDebug("Converting JSON result with {Rows} rows to DataTable", rows);
        
        if (rows.Length == 0)
            return dataTable;

        // Create columns from first row
        var firstRow = rows[0];
        foreach (var (key, value) in firstRow)
        {
            var columnType = value switch
            {
                long => typeof(decimal),
                string => typeof(string),
                bool => typeof(bool),
                _ => typeof(string)
            };
            dataTable.Columns.Add(key, columnType);
        }

        // Add data rows
        foreach (var row in rows)
        {
            var dataRow = dataTable.NewRow();
            foreach (var (key, value) in row)
            {
                dataRow[key] = value;
            }
            dataTable.Rows.Add(dataRow);
        }

        return dataTable;
    }
}