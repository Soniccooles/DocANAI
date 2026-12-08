using DocANAI.Api.Infrastructure.Storage;
using DocANAI.Persistence.Context;
using DocANAI.Persistence.Context.Interceptors;
using Microsoft.EntityFrameworkCore;

namespace DocANAI.Api.Extensions;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<PostgreSqlDbContext>(options =>
            options.UseNpgsql(connectionString)
                .AddInterceptors(new UpdateAuditsSaveChangesInterceptor())
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));

        services.AddSingleton<IMinioService, MinioService>();

        return services;
    }
}