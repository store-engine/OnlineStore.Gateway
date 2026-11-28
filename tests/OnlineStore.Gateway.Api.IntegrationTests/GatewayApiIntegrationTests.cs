using System.Net;
using System.Net.Http.Json;

namespace OnlineStore.Gateway.Api.IntegrationTests;

[Collection("GatewayIntegration")]
public class GatewayApiIntegrationTests
{
    [Fact]
    public async Task Gateway_graphql_path_is_exposed()
    {
        using var envScope = new GatewayEnvironmentScope();
        await using var factory = new GatewayWebApplicationFactory();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/gateway/graphql");

        Assert.NotEqual(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Root_path_is_not_mapped_to_graphql()
    {
        using var envScope = new GatewayEnvironmentScope();
        await using var factory = new GatewayWebApplicationFactory();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Cors_preflight_returns_allowed_origin_header_for_whitelisted_origin()
    {
        using var envScope = new GatewayEnvironmentScope("http://allowed.example");
        await using var factory = new GatewayWebApplicationFactory();
        var client = factory.CreateClient();
        var request = new HttpRequestMessage(HttpMethod.Options, "/gateway/graphql");
        request.Headers.Add("Origin", "http://allowed.example");
        request.Headers.Add("Access-Control-Request-Method", "POST");

        var response = await client.SendAsync(request);

        Assert.True(response.Headers.TryGetValues("Access-Control-Allow-Origin", out var values));
        Assert.Contains("http://allowed.example", values);
    }

    [Fact]
    public async Task Cors_preflight_does_not_return_origin_header_for_disallowed_origin()
    {
        using var envScope = new GatewayEnvironmentScope("http://allowed.example");
        await using var factory = new GatewayWebApplicationFactory();
        var client = factory.CreateClient();
        var request = new HttpRequestMessage(HttpMethod.Options, "/gateway/graphql");
        request.Headers.Add("Origin", "http://blocked.example");
        request.Headers.Add("Access-Control-Request-Method", "POST");

        var response = await client.SendAsync(request);

        Assert.False(response.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Fact]
    public async Task Graphql_post_with_empty_payload_returns_client_or_server_error()
    {
        using var envScope = new GatewayEnvironmentScope();
        await using var factory = new GatewayWebApplicationFactory();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/gateway/graphql", new { });

        Assert.Contains(response.StatusCode, new[] { HttpStatusCode.BadRequest, HttpStatusCode.InternalServerError });
    }

    [Fact]
    public async Task Graphql_post_with_typename_query_returns_non_not_found_status()
    {
        using var envScope = new GatewayEnvironmentScope();
        await using var factory = new GatewayWebApplicationFactory();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/gateway/graphql", new { query = "query { __typename }" });

        Assert.NotEqual(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Graphql_post_allows_authorization_header_passthrough()
    {
        using var envScope = new GatewayEnvironmentScope();
        await using var factory = new GatewayWebApplicationFactory();
        var client = factory.CreateClient();
        var request = new HttpRequestMessage(HttpMethod.Post, "/gateway/graphql")
        {
            Content = JsonContent.Create(new { query = "query { __typename }" })
        };
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "integration-token");

        var response = await client.SendAsync(request);

        Assert.NotEqual(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Graphql_get_request_does_not_return_not_found()
    {
        using var envScope = new GatewayEnvironmentScope();
        await using var factory = new GatewayWebApplicationFactory();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/gateway/graphql?query={__typename}");

        Assert.NotEqual(HttpStatusCode.NotFound, response.StatusCode);
    }
}
