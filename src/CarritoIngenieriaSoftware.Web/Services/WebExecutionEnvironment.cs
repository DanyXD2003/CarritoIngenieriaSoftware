using CarritoIngenieriaSoftware.Application.Abstractions;
using Microsoft.Extensions.Hosting;

namespace CarritoIngenieriaSoftware.Web.Services;

public sealed class WebExecutionEnvironment(IHostEnvironment hostEnvironment) : IExecutionEnvironment
{
    private readonly IHostEnvironment _hostEnvironment = hostEnvironment;

    public string EnvironmentName => _hostEnvironment.EnvironmentName;
}
