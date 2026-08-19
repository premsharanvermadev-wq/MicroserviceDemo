using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NotificationService.Infrastructure.Consumers;

namespace NotificationService.Infrastructure.SharedDependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMassTransit(config =>
        {
            config.AddConsumer<NotificationConsumer>();

            config.UsingRabbitMq((ctx, cfg) =>
            {
                cfg.Host(configuration["RabbitMQ:Host"] ?? "localhost", "/", h =>
                {
                    h.Username(configuration["RabbitMQ:User"] ?? "guest");
                    h.Password(configuration["RabbitMQ:Pass"] ?? "guest");
                });

                cfg.ReceiveEndpoint("notification-service-queue", ep =>
                {
                    ep.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(3)));
                    ep.ConfigureConsumer<NotificationConsumer>(ctx);
                });
            });
        });

        return services;
    }
}