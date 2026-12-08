using DocANAI.Api.Infrastructure.Caching;
using StackExchange.Redis;

namespace DocANAI.Api.Extensions;

public static class CachingExtensions
{
    public static IServiceCollection AddRedisCaching(this IServiceCollection services, IConfiguration configuration)
    {
        var redisConfiguration = configuration.GetConnectionString("Redis") ?? "localhost:6379";

        services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisConfiguration));
        services.AddSingleton<ICacheService, CacheService>();

        return services;
    }
}