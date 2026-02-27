using CarritoIngenieriaSoftware.Domain.Entities;

namespace CarritoIngenieriaSoftware.Application.Abstractions;

public interface IAppDbContext
{
    IQueryable<SystemInfo> SystemInfos { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
