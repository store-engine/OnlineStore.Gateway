using Microsoft.AspNetCore.Http;
using OnlineStore.Gateway.Api;

namespace OnlineStore.Gateway.Api.IntegrationTests;

public class ProgramIntegrationTests
{
    [Fact]
    public void LoadServiceConfigs_ReadsRepositoryConfig()
    {
        var configPath = GetRepositoryConfigPath();
        var configs = Program.LoadServiceConfigs(configPath);

        Assert.True(configs.Count >= 4);
        Assert.Contains(configs, item => item.Name == "authservice");
    }

    [Fact]
    public void ApplyServiceUrisFromEnvironment_MapsAuthUri()
    {
        var service = new ServiceConfig { Name = "authservice" };
        Program.ApplyServiceUrisFromEnvironment(new[] { service }, key => key == "AUTH_SERVICE_URL" ? "http://auth-service" : null);
        Assert.Equal("http://auth-service", service.Uri);
    }

    [Fact]
    public void ApplyServiceUrisFromEnvironment_MapsProductUri()
    {
        var service = new ServiceConfig { Name = "productservice" };
        Program.ApplyServiceUrisFromEnvironment(new[] { service }, key => key == "PRODUCT_SERVICE_URL" ? "http://product-service" : null);
        Assert.Equal("http://product-service", service.Uri);
    }

    [Fact]
    public void ApplyServiceUrisFromEnvironment_MapsManagerUri()
    {
        var service = new ServiceConfig { Name = "managerservice" };
        Program.ApplyServiceUrisFromEnvironment(new[] { service }, key => key == "MANAGER_SERVICE_URL" ? "http://manager-service" : null);
        Assert.Equal("http://manager-service", service.Uri);
    }

    [Fact]
    public void ApplyServiceUrisFromEnvironment_MapsOrderUri()
    {
        var service = new ServiceConfig { Name = "orderservice" };
        Program.ApplyServiceUrisFromEnvironment(new[] { service }, key => key == "ORDER_SERVICE_URL" ? "http://order-service" : null);
        Assert.Equal("http://order-service", service.Uri);
    }

    [Fact]
    public void BuildCorsOrigins_ProducesExpectedCount()
    {
        var origins = Program.BuildCorsOrigins("http://localhost:8080;http://host.docker.internal:8080");
        Assert.Equal(2, origins.Length);
    }

    [Fact]
    public void TryGetAuthorizationHeader_ReturnsParsedValue()
    {
        var headers = new HeaderDictionary
        {
            ["Authorization"] = "Bearer integration-token"
        };

        var parsed = Program.TryGetAuthorizationHeader(headers);
        Assert.NotNull(parsed);
        Assert.Equal("integration-token", parsed!.Parameter);
    }

    [Fact]
    public void ApplyServiceUrisFromEnvironment_DoesNotChangeUnknownName()
    {
        var service = new ServiceConfig { Name = "custom", Uri = "http://unchanged" };
        Program.ApplyServiceUrisFromEnvironment(new[] { service }, _ => "http://changed" );

        Assert.Equal("http://unchanged", service.Uri);
    }

    private static string GetRepositoryConfigPath()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current != null)
        {
            var candidate = Path.Combine(current.FullName, "service-configs.json");
            if (File.Exists(candidate))
            {
                return candidate;
            }

            current = current.Parent;
        }

        throw new FileNotFoundException("service-configs.json was not found from test output roots.");
    }
}
