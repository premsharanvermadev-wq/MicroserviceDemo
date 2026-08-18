using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Common.Caching;

public static class RedisExtensions
{
    public static IServiceCollection AddCustomRedisCache(this IServiceCollection services, string connectionString)
    {
        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = connectionString;
            options.InstanceName = "ECommerce_";
        });

        return services;
    }
}