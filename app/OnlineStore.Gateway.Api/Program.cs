using HotChocolate.AspNetCore.Serialization;
using HotChocolate.AspNetCore;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Http;

namespace OnlineStore.Gateway.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddCors(options =>
        {
            var origins = BuildCorsOrigins(Environment.GetEnvironmentVariable("CORS_ORIGINS"));
            options.AddPolicy(name: MyAllowSpecificOrigins,
                              builder =>
                              {
                                  builder.WithOrigins(origins)                                  
                                        .AllowAnyHeader()
                                        .AllowAnyMethod();
                              });
        });

        builder.Services.AddHttpContextAccessor();
        builder.Services.AddHttpResponseFormatter(new HttpResponseFormatterOptions
        {
            HttpTransportVersion = HttpTransportVersion.Legacy
        });

        var grapqlSrv = builder.Services.AddGraphQLServer();
        var services = GetServiceConfigs();
        ApplyServiceUrisFromEnvironment(services, Environment.GetEnvironmentVariable);

        foreach (var item in services)
        {
            builder.Services.AddHttpClient(item.Name, (sp, client) =>
            {
                var context = sp.GetRequiredService<IHttpContextAccessor>().HttpContext;

                var authHeader = TryGetAuthorizationHeader(context?.Request.Headers);
                if (authHeader != null)
                {
                    client.DefaultRequestHeaders.Authorization = authHeader;
                }

                client.BaseAddress = new Uri(item.Uri);
                client.CancelPendingRequests();
            });
            
            grapqlSrv.AddRemoteSchema(item.Name, item.IgnoreRootTypes);

            if (!string.IsNullOrEmpty(item.SchemaFileName))
            {
                grapqlSrv.AddTypeExtensionsFromFile(item.SchemaFileName);
            }
        }

        var app = builder.Build();

        app.UseCors(MyAllowSpecificOrigins);
        app.UseWebSockets();
        app.MapGraphQL("/gateway/graphql");

        app.Run();
    }

    private static List<ServiceConfig> GetServiceConfigs()
    {
        var fileName = "./service-configs.json";
        return LoadServiceConfigs(fileName);
    }

    internal static string[] BuildCorsOrigins(string? corsOrigins)
    {
        return corsOrigins?.Split(';') ?? Array.Empty<string>();
    }

    internal static List<ServiceConfig> LoadServiceConfigs(string fileName)
    {
        using var reader = new StreamReader(fileName);
        var json = reader.ReadToEnd();
        return JsonConvert.DeserializeObject<List<ServiceConfig>>(json) ?? new List<ServiceConfig>();
    }

    internal static void ApplyServiceUrisFromEnvironment(
        IEnumerable<ServiceConfig> services,
        Func<string, string?> environmentReader)
    {
        foreach (var service in services)
        {
            switch (service.Name)
            {
                case "authservice":
                    service.Uri = environmentReader("AUTH_SERVICE_URL");
                    break;
                case "productservice":
                    service.Uri = environmentReader("PRODUCT_SERVICE_URL");
                    break;
                case "managerservice":
                    service.Uri = environmentReader("MANAGER_SERVICE_URL");
                    break;
                case "orderservice":
                    service.Uri = environmentReader("ORDER_SERVICE_URL");
                    break;
            }
        }
    }

    internal static AuthenticationHeaderValue? TryGetAuthorizationHeader(IHeaderDictionary? headers)
    {
        if (headers == null || !headers.ContainsKey("Authorization"))
        {
            return null;
        }

        var value = headers["Authorization"].ToString();
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        try
        {
            return AuthenticationHeaderValue.Parse(value);
        }
        catch (FormatException)
        {
            return null;
        }
    }
}
