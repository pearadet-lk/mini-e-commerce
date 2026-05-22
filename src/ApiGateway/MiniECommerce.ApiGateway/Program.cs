using Yarp.ReverseProxy.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("yarp.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"yarp.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .AddConfigFilter<GatewayConfigFilter>();

var app = builder.Build();

app.UseCors();

app.MapGet("/", (IConfiguration config) => Results.Ok(new
{
    gateway = config["Gateway:Title"] ?? "Mini E-Commerce API Gateway",
    technology = "YARP (Yet Another Reverse Proxy)",
    routes = new[]
    {
        new { path = "/api/users/*", destination = "User API (5001)" },
        new { path = "/api/products/*", destination = "Product API (5002)" },
        new { path = "/api/orders/*", destination = "Order API (5003)" }
    },
    note = "Inventory is internal gRPC only (port 5004), not exposed through the gateway."
}));

app.MapGet("/health", () => Results.Ok(new { status = "healthy", gateway = "yarp" }));

app.MapReverseProxy();

app.Run();

/// <summary>
/// Ensures Authorization and other client headers are forwarded to backend services.
/// </summary>
internal sealed class GatewayConfigFilter : IProxyConfigFilter
{
    public ValueTask<ClusterConfig> ConfigureClusterAsync(ClusterConfig cluster, CancellationToken cancel)
        => new(cluster);

    public ValueTask<RouteConfig> ConfigureRouteAsync(RouteConfig route, ClusterConfig? cluster, CancellationToken cancel)
    {
        var transforms = route.Transforms ?? new List<IReadOnlyDictionary<string, string>>();

        var updated = transforms.ToList();
        updated.Add(new Dictionary<string, string>
        {
            ["RequestHeaderOriginalHost"] = "true",
            ["X-Forwarded"] = "Append",
            ["ClientCert"] = "Off"
        });

        return new ValueTask<RouteConfig>(route with { Transforms = updated });
    }
}
