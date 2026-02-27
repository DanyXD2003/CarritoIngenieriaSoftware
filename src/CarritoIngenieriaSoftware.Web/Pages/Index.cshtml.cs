using CarritoIngenieriaSoftware.Application.DTOs;
using CarritoIngenieriaSoftware.Application.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarritoIngenieriaSoftware.Web.Pages;

public sealed class IndexModel(ISystemInfoService systemInfoService) : PageModel
{
    private readonly ISystemInfoService _systemInfoService = systemInfoService;

    public SystemInfoDto SystemInfo { get; private set; } =
        new("CarritoIngenieriaSoftware", "0.1.0", "Unknown", DateTime.UtcNow);

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        SystemInfo = await _systemInfoService.GetAsync(cancellationToken);
    }
}
