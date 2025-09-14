using System;
using System.Data;
using System.Data.Common;
using FluentMigrator.Repl.Contracts;
using FluentMigrator.Runner.Processors.Postgres;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FluentMigrator.Repl.Services;

public class PGliteDbFactory : PostgresDbFactory
{
    private readonly IServiceProvider _serviceProvider;
    private IPGliteService _pgliteService;

    public PGliteDbFactory(IServiceProvider serviceProvider) : base(serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _pgliteService = serviceProvider.GetRequiredService<IPGliteService>();
    }

    protected override DbProviderFactory CreateFactory()
    {
        return new PGliteDbProviderFactory(_pgliteService, _serviceProvider.GetRequiredService<ILogger<PGliteDbProviderFactory>>());
    }
}