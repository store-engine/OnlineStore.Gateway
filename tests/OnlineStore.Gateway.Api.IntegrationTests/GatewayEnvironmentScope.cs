namespace OnlineStore.Gateway.Api.IntegrationTests;

internal sealed class GatewayEnvironmentScope : IDisposable
{
    private readonly Dictionary<string, string?> _previousValues = new();

    public GatewayEnvironmentScope(string corsOrigins = "http://localhost:8080")
    {
        Set("AUTH_SERVICE_URL", "http://127.0.0.1:65530/graphql");
        Set("PRODUCT_SERVICE_URL", "http://127.0.0.1:65531/graphql");
        Set("MANAGER_SERVICE_URL", "http://127.0.0.1:65532/graphql");
        Set("ORDER_SERVICE_URL", "http://127.0.0.1:65533/graphql");
        Set("CORS_ORIGINS", corsOrigins);
    }

    public void Dispose()
    {
        foreach (var pair in _previousValues)
        {
            Environment.SetEnvironmentVariable(pair.Key, pair.Value);
        }
    }

    private void Set(string key, string? value)
    {
        _previousValues[key] = Environment.GetEnvironmentVariable(key);
        Environment.SetEnvironmentVariable(key, value);
    }
}
