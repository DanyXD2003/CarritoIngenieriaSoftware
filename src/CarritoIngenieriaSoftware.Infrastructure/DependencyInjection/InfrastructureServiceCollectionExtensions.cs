using CarritoIngenieriaSoftware.Application.Abstractions;
using CarritoIngenieriaSoftware.Domain.Entities;
using CarritoIngenieriaSoftware.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CarritoIngenieriaSoftware.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseInMemoryDatabase("CarritoIngenieriaSoftwareDb"));

        services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());

        return services;
    }

    public static async Task InitializeInfrastructureAsync(
        this IServiceProvider serviceProvider,
        CancellationToken cancellationToken = default)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await dbContext.Database.EnsureCreatedAsync(cancellationToken);

        if (!await dbContext.SystemInfos.AnyAsync(cancellationToken))
        {
            dbContext.SystemInfos.Add(new SystemInfo
            {
                Id = 1,
                Name = "CarritoIngenieriaSoftware",
                Version = "0.1.0"
            });

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
