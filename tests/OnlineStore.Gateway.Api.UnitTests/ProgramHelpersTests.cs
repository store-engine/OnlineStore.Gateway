using Microsoft.AspNetCore.Http;
using OnlineStore.Gateway.Api;

namespace OnlineStore.Gateway.Api.UnitTests;

public class ProgramHelpersTests
{
    [Fact]
    public void BuildCorsOrigins_returns_empty_when_value_is_null()
    {
        var result = Program.BuildCorsOrigins(null);

        Assert.Empty(result);
    }

    [Fact]
    public void BuildCorsOrigins_splits_semicolon_delimited_values()
    {
        var result = Program.BuildCorsOrigins("https://a.test;https://b.test");

        Assert.Equal(new[] { "https://a.test", "https://b.test" }, result);
    }

    [Fact]
    public void LoadServiceConfigs_returns_deserialized_values()
    {
        var filePath = Path.Combine(AppContext.BaseDirectory, "service-configs.unit.json");
        File.WriteAllText(filePath, "[{\"name\":\"authservice\",\"uri\":\"http://localhost\",\"ignoreRootTypes\":true,\"schemaFileName\":\"schema.graphql\"}]");

        var result = Program.LoadServiceConfigs(filePath);

        Assert.Single(result);
        Assert.Equal("authservice", result[0].Name);
        Assert.Equal("http://localhost", result[0].Uri);
        Assert.True(result[0].IgnoreRootTypes);
        Assert.Equal("schema.graphql", result[0].SchemaFileName);
    }

    [Fact]
    public void LoadServiceConfigs_returns_empty_collection_for_null_json()
    {
        var filePath = Path.Combine(AppContext.BaseDirectory, "service-configs.empty.json");
        File.WriteAllText(filePath, "null");

        var result = Program.LoadServiceConfigs(filePath);

        Assert.Empty(result);
    }

    [Fact]
    public void ApplyServiceUrisFromEnvironment_sets_known_service_urls()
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
            "AUTH_SERVICE_URL" => "http://auth.local/graphql",
            "PRODUCT_SERVICE_URL" => "http://product.local/graphql",
            "MANAGER_SERVICE_URL" => "http://manager.local/graphql",
            "ORDER_SERVICE_URL" => "http://order.local/graphql",
            _ => null
        });

        Assert.Equal("http://auth.local/graphql", services[0].Uri);
        Assert.Equal("http://product.local/graphql", services[1].Uri);
        Assert.Equal("http://manager.local/graphql", services[2].Uri);
        Assert.Equal("http://order.local/graphql", services[3].Uri);
    }

    [Fact]
    public void ApplyServiceUrisFromEnvironment_does_not_change_unknown_service()
    {
        var services = new List<ServiceConfig>
        {
            new() { Name = "unknownservice", Uri = "http://original" }
        };

        Program.ApplyServiceUrisFromEnvironment(services, _ => "http://new");

        Assert.Equal("http://original", services[0].Uri);
    }

    [Fact]
    public void TryGetAuthorizationHeader_returns_null_when_headers_are_null()
    {
        var result = Program.TryGetAuthorizationHeader(null);

        Assert.Null(result);
    }

    [Fact]
    public void TryGetAuthorizationHeader_returns_null_when_header_missing()
    {
        var headers = new HeaderDictionary();

        var result = Program.TryGetAuthorizationHeader(headers);

        Assert.Null(result);
    }

    [Fact]
    public void TryGetAuthorizationHeader_returns_null_for_invalid_value()
    {
        var headers = new HeaderDictionary
        {
            ["Authorization"] = "\""
        };

        var result = Program.TryGetAuthorizationHeader(headers);

        Assert.Null(result);
    }

    [Fact]
    public void TryGetAuthorizationHeader_parses_valid_header()
    {
        var headers = new HeaderDictionary
        {
            ["Authorization"] = "Bearer token-value"
        };

        var result = Program.TryGetAuthorizationHeader(headers);

        Assert.NotNull(result);
        Assert.Equal("Bearer", result!.Scheme);
        Assert.Equal("token-value", result.Parameter);
    }
}
