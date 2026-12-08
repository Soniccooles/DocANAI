using System.Text.Json.Serialization;
using DocANAI.Api.Common.Middleware.Filters;

namespace DocANAI.Api.Extensions;

public static class ControllersExtensions
{
    public static IServiceCollection AddApiControllers(this IServiceCollection services)
    {
        services.AddControllers(options => options.Filters.Add<GlobalExceptionFilter>())
            .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        return services;
    }
}