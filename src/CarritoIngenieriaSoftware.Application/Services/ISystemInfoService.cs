using CarritoIngenieriaSoftware.Application.DTOs;

namespace CarritoIngenieriaSoftware.Application.Services;

public interface ISystemInfoService
{
    Task<SystemInfoDto> GetAsync(CancellationToken cancellationToken = default);
}
