using Microsoft.OpenApi.Models;
using SimpleLogisticsDemo.Application;
using SimpleLogisticsDemo.Contracts.Orders;
using SimpleLogisticsDemo.Application.Services;
using SimpleLogisticsDemo.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "SimpleLogisticsDemo API", Version = "v1" });
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseCors();

// Enforce predictable local URLs when not provided via ASPNETCORE_URLS (helps avoid default http://localhost:5000)
// You can still override with env var or launch profile.
var urlsFromEnv = Environment.GetEnvironmentVariable("ASPNETCORE_URLS");
if (string.IsNullOrWhiteSpace(urlsFromEnv))
{
    app.Logger.LogInformation("ASPNETCORE_URLS not set. Using default local URLs https://localhost:5171 and http://localhost:5170.");
    try
    {
        app.Urls.Add("https://localhost:5171");
        app.Urls.Add("http://localhost:5170");
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex, "Failed to add default URLs. The app will continue with existing bindings.");
    }
}

// Redirect HTTP -> HTTPS when both are available
app.UseHttpsRedirection();

// Enable Swagger in Development, when explicitly allowed via env flag, or when running on localhost (developer convenience)
var enableSwaggerFlag = Environment.GetEnvironmentVariable("ASPNETCORE_ENABLE_SWAGGER");
var isLocalhost = app.Urls.Any(u =>
    u.Contains("localhost", StringComparison.OrdinalIgnoreCase) ||
    u.Contains("127.0.0.1", StringComparison.OrdinalIgnoreCase));

var enableSwagger = app.Environment.IsDevelopment() ||
                    string.Equals(enableSwaggerFlag, "true", StringComparison.OrdinalIgnoreCase) ||
                    isLocalhost;

if (enableSwagger)
{
    app.Logger.LogInformation(
        "Swagger UI enabled. Environment: {env}; ASPNETCORE_ENABLE_SWAGGER={flag}; isLocalhost={isLocal}",
        app.Environment.EnvironmentName, enableSwaggerFlag ?? "<null>", isLocalhost);
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/api/orders", async (IOrderService service, CancellationToken ct) =>
{
    var orders = await service.ListAsync(ct);
    return Results.Ok(orders);
});

app.MapGet("/api/orders/{id:guid}", async (Guid id, IOrderService service, CancellationToken ct) =>
{
    var order = await service.GetByIdAsync(id, ct);
    return order is not null ? Results.Ok(order) : Results.NotFound();
});

app.MapPost("/api/orders", async (CreateOrderRequest request, IOrderService service, CancellationToken ct) =>
{
    var created = await service.CreateAsync(request, ct);
    return Results.Created($"/api/orders/{created.Id}", created);
});

app.MapPut("/api/orders/{id:guid}/status", async (Guid id, ChangeOrderStatusRequest request, IOrderService service, CancellationToken ct) =>
{
    var ok = await service.ChangeStatusAsync(id, request, ct);
    return ok ? Results.NoContent() : Results.NotFound();
});

app.Run();
