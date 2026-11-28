using Microsoft.AspNetCore.Http;
using OnlineStore.Gateway.Api;
using System.Net.Http.Headers;

namespace OnlineStore.Gateway.Api.UnitTests;

public class ProgramTests
{
    [Fact]
    public void BuildCorsOrigins_ReturnsEmpty_WhenValueMissing()
    {
        var origins = Program.BuildCorsOrigins(null);
        Assert.Empty(origins);
    }

    [Fact]
    public void BuildCorsOrigins_SplitsBySemicolon()
    {
        var origins = Program.BuildCorsOrigins("http://a;http://b");
        Assert.Equal(new[] { "http://a", "http://b" }, origins);
    }

    [Fact]
    public void LoadServiceConfigs_ReadsCommentedJson()
    {
        var file = Path.Combine(AppContext.BaseDirectory, $"{Guid.NewGuid():N}-service-configs.json");
        try
        {
            File.WriteAllText(file, "[\n  // comment\n  {\"name\":\"authservice\",\"schemaFileName\":\"\",\"ignoreRootTypes\":false}\n]");
            var configs = Program.LoadServiceConfigs(file);
            Assert.Single(configs);
            Assert.Equal("authservice", configs[0].Name);
        }
        finally
        {
            File.Delete(file);
        }
    }

    [Fact]
    public void ApplyServiceUrisFromEnvironment_SetsKnownUris()
    {
        var services = new List<ServiceConfig>
        {
            new() { Name = "authservice" },
            new() { Name = "productservice" },
            new() { Name = "managerservice" },
            new() { Name = "orderservice" }
        };

        Program.ApplyServiceUrisFromEnvironment(services, key => key switch
        {
            "AUTH_SERVICE_URL" => "http://auth",
            "PRODUCT_SERVICE_URL" => "http://product",
            "MANAGER_SERVICE_URL" => "http://manager",
            "ORDER_SERVICE_URL" => "http://order",
            _ => null
        });

        Assert.Equal("http://auth", services[0].Uri);
        Assert.Equal("http://product", services[1].Uri);
        Assert.Equal("http://manager", services[2].Uri);
        Assert.Equal("http://order", services[3].Uri);
    }

    [Fact]
    public void ApplyServiceUrisFromEnvironment_DoesNotChangeUnknownService()
    {
        var service = new ServiceConfig { Name = "unknown", Uri = "http://existing" };
        Program.ApplyServiceUrisFromEnvironment(new[] { service }, _ => "http://new");
        Assert.Equal("http://existing", service.Uri);
    }

    [Fact]
    public void TryGetAuthorizationHeader_ReturnsNull_WhenHeaderMissing()
    {
        var headers = new HeaderDictionary();
        var header = Program.TryGetAuthorizationHeader(headers);
        Assert.Null(header);
    }

    [Fact]
    public void TryGetAuthorizationHeader_ReturnsParsedHeader()
    {
        var headers = new HeaderDictionary
        {
            ["Authorization"] = "Bearer token-value"
        };

        var header = Program.TryGetAuthorizationHeader(headers);

        Assert.NotNull(header);
        Assert.Equal("Bearer", header!.Scheme);
        Assert.Equal("token-value", header.Parameter);
    }

    [Fact]
    public void TryGetAuthorizationHeader_ReturnsNull_WhenHeaderIsInvalid()
    {
        var headers = new HeaderDictionary
        {
            ["Authorization"] = "\""
        };

        var header = Program.TryGetAuthorizationHeader(headers);
        Assert.Null(header);
    }

    [Fact]
    public void ServiceConfig_IgnoreRootTypes_DefaultsFalse()
    {
        var config = new ServiceConfig();
        Assert.False(config.IgnoreRootTypes);
    }

    [Fact]
    public void ServiceConfig_AllowsPropertyAssignment()
    {
        var config = new ServiceConfig
        {
            Name = "authservice",
            Uri = "http://service",
            SchemaFileName = "./schema.graphql",
            IgnoreRootTypes = true
        };

        Assert.Equal("authservice", config.Name);
        Assert.Equal("http://service", config.Uri);
        Assert.Equal("./schema.graphql", config.SchemaFileName);
        Assert.True(config.IgnoreRootTypes);
    }
}
