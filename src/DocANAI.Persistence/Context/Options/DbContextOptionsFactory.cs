using DocANAI.Persistence.Context.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DocANAI.Persistence.Context.Options;

public static class DbContextOptionsFactory
{
    private static readonly ILoggerFactory ConsoleLoggerFactory = LoggerFactory.Create(x => x.AddConsole());

    public static DbContextOptions<TDbContext> CreateOptions<TDbContext>(string? connectionString)
        where TDbContext : DbContext
        => new DbContextOptionsBuilder<TDbContext>()
            .UseNpgsql(connectionString, o => o.UseVector())
            .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
            .AddInterceptors(new UpdateAuditsSaveChangesInterceptor())
            .UseLoggerFactory(ConsoleLoggerFactory)
            .Options;
}