using System;
using System.Data;
using System.Data.Common;
using FluentMigrator.Repl.Contracts;

namespace FluentMigrator.Repl.Services;

public class PGliteDbConnection : DbConnection
{
    private readonly IPGliteService _pgliteService;
    private ConnectionState _state = ConnectionState.Closed;

    public PGliteDbConnection(IPGliteService pgliteService)
    {
        _pgliteService = pgliteService;
    }

    public override string ConnectionString { get; set; } = "";
    public override int ConnectionTimeout => 30;
    public override string Database => "pglite";
    public override string DataSource => "pglite";
    public override string ServerVersion => "0.2";
    public override ConnectionState State => _state;

    protected override DbTransaction BeginDbTransaction(IsolationLevel isolationLevel) => new PGliteDbTransaction(this, isolationLevel);

    public override void ChangeDatabase(string databaseName)
    {
    }

    public override void Close()
    {
        _state = ConnectionState.Closed;
    }

    protected override DbCommand CreateDbCommand()
    {
        return new PGliteDbCommand(_pgliteService) { Connection = this };
    }

    public override void Open()
    {
        _state = ConnectionState.Open;
    }
}