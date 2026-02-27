namespace CarritoIngenieriaSoftware.Domain.Entities;

public sealed class SystemInfo
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Version { get; set; } = string.Empty;
}
