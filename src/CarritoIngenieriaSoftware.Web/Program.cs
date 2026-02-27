using CarritoIngenieriaSoftware.Application.Abstractions;
using CarritoIngenieriaSoftware.Application.DependencyInjection;
using CarritoIngenieriaSoftware.Infrastructure.DependencyInjection;
using CarritoIngenieriaSoftware.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddControllers();

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices();
builder.Services.AddSingleton<IExecutionEnvironment, WebExecutionEnvironment>();

var app = builder.Build();

await app.Services.InitializeInfrastructureAsync();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapRazorPages();
app.MapControllers();

app.Run();
