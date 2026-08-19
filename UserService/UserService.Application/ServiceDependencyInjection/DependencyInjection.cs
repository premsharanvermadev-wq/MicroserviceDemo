namespace UserService.Application.ServiceDependencyInjection;


using global::UserService.Application.Interfaces;
using global::UserService.Application.Services;
using Microsoft.Extensions.DependencyInjection;


public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserServiceImpl>();
        return services;
    }
}
