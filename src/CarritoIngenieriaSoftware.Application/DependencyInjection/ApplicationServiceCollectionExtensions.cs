using CarritoIngenieriaSoftware.Application.Services;
using CarritoIngenieriaSoftware.Application.UseCases;
using Microsoft.Extensions.DependencyInjection;

namespace CarritoIngenieriaSoftware.Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ISystemInfoService, SystemInfoService>();
        return services;
    }
}
