using CarritoIngenieriaSoftware.Application.Abstractions;
using CarritoIngenieriaSoftware.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarritoIngenieriaSoftware.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options), IAppDbContext
{
    public DbSet<SystemInfo> SystemInfos => Set<SystemInfo>();

    IQueryable<SystemInfo> IAppDbContext.SystemInfos => SystemInfos.AsNoTracking();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SystemInfo>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(128);
            entity.Property(x => x.Version).IsRequired().HasMaxLength(32);
        });

        base.OnModelCreating(modelBuilder);
    }
}
