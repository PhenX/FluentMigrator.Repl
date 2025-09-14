using System.Data;
using System.Data.Common;

namespace FluentMigrator.Repl.Services;

public class PGliteDbTransaction : DbTransaction
{
    public PGliteDbTransaction(DbConnection? connection, IsolationLevel isolationLevel)
    {
        DbConnection = connection;
        IsolationLevel = isolationLevel;
    }
    
    public override void Commit()
    {
    }

    public override void Rollback()
    {
    }

    protected override DbConnection? DbConnection { get; }
    public override IsolationLevel IsolationLevel { get; }
}