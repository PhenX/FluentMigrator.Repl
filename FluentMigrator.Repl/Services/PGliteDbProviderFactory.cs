using System.Data.Common;
using FluentMigrator.Repl.Contracts;
using Microsoft.Extensions.Logging;

namespace FluentMigrator.Repl.Services;

public class PGliteDbProviderFactory : DbProviderFactory
{
    private readonly IPGliteService _pGliteService;
    private readonly ILogger<PGliteDbProviderFactory> _logger;

    public PGliteDbProviderFactory(IPGliteService pGliteService, ILogger<PGliteDbProviderFactory> logger)
    {
        _pGliteService = pGliteService;
        _logger = logger;
        _logger.LogDebug("PGliteDbProviderFactory initialized");
    }

    public override DbCommand? CreateCommand()
    {
        _logger.LogDebug("Creating new PGliteDbCommand");
        return new PGliteDbCommand(_pGliteService);
    }

    public override DbConnection? CreateConnection()
    {
        _logger.LogDebug("Creating new PGliteDbConnection");
        return new PGliteDbConnection(_pGliteService);
    }

    public override DbParameter? CreateParameter()
    {
        _logger.LogDebug("Creating new PGliteParameter");
        return new PGliteParameter();
    }
}