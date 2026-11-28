using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using OnlineStore.Gateway.Api;

namespace OnlineStore.Gateway.Api.IntegrationTests;

public sealed class GatewayWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _environment;

    public GatewayWebApplicationFactory(string environment = "Development")
    {
        _environment = environment;
    }

    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        builder.UseSetting(WebHostDefaults.EnvironmentKey, _environment);
    }
}
