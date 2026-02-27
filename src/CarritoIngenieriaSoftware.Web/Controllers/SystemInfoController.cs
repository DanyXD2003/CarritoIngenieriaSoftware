using CarritoIngenieriaSoftware.Application.DTOs;
using CarritoIngenieriaSoftware.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CarritoIngenieriaSoftware.Web.Controllers;

[ApiController]
[Route("api/system-info")]
public sealed class SystemInfoController(ISystemInfoService systemInfoService) : ControllerBase
{
    private readonly ISystemInfoService _systemInfoService = systemInfoService;

    [HttpGet]
    [ProducesResponseType(typeof(SystemInfoDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<SystemInfoDto>> Get(CancellationToken cancellationToken)
    {
        var response = await _systemInfoService.GetAsync(cancellationToken);
        return Ok(response);
    }
}
