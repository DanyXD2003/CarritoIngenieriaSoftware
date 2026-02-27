using CarritoIngenieriaSoftware.Application.Abstractions;
using CarritoIngenieriaSoftware.Application.DTOs;
using CarritoIngenieriaSoftware.Application.Services;

namespace CarritoIngenieriaSoftware.Application.UseCases;

public sealed class SystemInfoService(
    IAppDbContext dbContext,
    IExecutionEnvironment executionEnvironment) : ISystemInfoService
{
    private readonly IAppDbContext _dbContext = dbContext;
    private readonly IExecutionEnvironment _executionEnvironment = executionEnvironment;

    public Task<SystemInfoDto> GetAsync(CancellationToken cancellationToken = default)
    {
        var systemInfo = _dbContext.SystemInfos.FirstOrDefault();

        var result = new SystemInfoDto(
            systemInfo?.Name ?? "CarritoIngenieriaSoftware",
            systemInfo?.Version ?? "0.1.0",
            _executionEnvironment.EnvironmentName,
            DateTime.UtcNow);

        return Task.FromResult(result);
    }
}
