namespace CarritoIngenieriaSoftware.Application.DTOs;

public sealed record SystemInfoDto(
    string Name,
    string Version,
    string Environment,
    DateTime UtcNow);
