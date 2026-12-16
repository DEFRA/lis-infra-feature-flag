// <copyright file="ApiDocumentationTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Api.Tests.Documentation;

using System.Net;
using System.Text.Json;
using Defra.Livestock.Infra.FeatureFlag.Api.Documentation;
using Defra.Livestock.Infra.FeatureFlag.Api.Endpoints.Health;
using Defra.Livestock.Infra.FeatureFlag.Api.Endpoints.Public;
using Defra.Livestock.Infra.FeatureFlag.Api.Endpoints.Resources;
using Defra.Livestock.Infra.FeatureFlag.Api.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;

public class ApiDocumentationTests
{
    [Fact]
    public async Task UseApiDocumentation_ShouldNotServeDocs_WhenDisabled()
    {
        await using var app = await StartApp(docsEnabled: false);
        using var client = CreateClient(app);

        var document = await client.GetAsync("/openapi/v1.json", TestContext.Current.CancellationToken);
        var ui = await client.GetAsync("/scalar/", TestContext.Current.CancellationToken);

        document.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        ui.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UseApiDocumentation_ShouldServeDocsWithoutApiKeyOrCorrelationId_WhenEnabled()
    {
        await using var app = await StartApp(docsEnabled: true);
        using var client = CreateClient(app);

        var document = await client.GetAsync("/openapi/v1.json", TestContext.Current.CancellationToken);
        var ui = await client.GetAsync("/scalar/", TestContext.Current.CancellationToken);

        document.StatusCode.ShouldBe(HttpStatusCode.OK);
        ui.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task OpenApiDocument_ShouldDescribeTheHeadersEachEndpointRequires()
    {
        await using var app = await StartApp(docsEnabled: true);
        using var client = CreateClient(app);

        var json = await client.GetStringAsync("/openapi/v1.json", TestContext.Current.CancellationToken);
        using var document = JsonDocument.Parse(json);
        var paths = document.RootElement.GetProperty("paths");

        var scheme = document.RootElement.GetProperty("components").GetProperty("securitySchemes")
            .GetProperty(ApiDocumentationTransformer.ApiKeySchemeName);
        scheme.GetProperty("type").GetString().ShouldBe("apiKey");
        scheme.GetProperty("in").GetString().ShouldBe("header");
        scheme.GetProperty("name").GetString().ShouldBe("x-api-key");

        var health = paths.GetProperty("/health").GetProperty("get");
        health.TryGetProperty("security", out _).ShouldBeFalse();
        HeaderParameters(health).ShouldBeEmpty();

        var role = paths.GetProperty("/role").GetProperty("get");
        role.GetProperty("security").GetArrayLength().ShouldBe(1);
        HeaderParameters(role).ShouldBe([("x-cdp-request-id", true)]);

        var evaluateFlag = paths.GetProperty("/evaluate/{groupName}/{flagName}").GetProperty("get");
        HeaderParameters(evaluateFlag).ShouldBe(
        [
            ("x-cdp-request-id", true),
            ("product-name", true),
            ("environment-name", true),
            ("role-name", false),
        ]);

        paths.EnumerateObject().ShouldNotContain(path => path.Name.StartsWith("/openapi", StringComparison.Ordinal));
    }

    private static List<(string Name, bool Required)> HeaderParameters(JsonElement operation) =>
        operation.TryGetProperty("parameters", out var parameters)
            ? parameters.EnumerateArray()
                .Where(parameter => parameter.GetProperty("in").GetString() == "header")
                .Select(parameter => (
                    parameter.GetProperty("name").GetString()!,
                    parameter.TryGetProperty("required", out var required) && required.GetBoolean()))
                .ToList()
            : [];

    private static HttpClient CreateClient(WebApplication app) => new() { BaseAddress = new Uri(app.Urls.First()) };

    // Starts the real pipeline on a free port, including the API key and correlation id middleware.
    private static async Task<WebApplication> StartApp(bool docsEnabled)
    {
        var builder = WebApplication.CreateBuilder();
        builder.Configuration["ServiceApiKey"] = "test";
        builder.Configuration[ApiDocumentationExtensions.EnabledSetting] = docsEnabled.ToString();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddRequests(builder.Configuration);
        builder.Services.AddApiDocumentation();

        var app = builder.Build();
        app.UseRouting();
        app.UseRequests();
        app.UseHealthEndpoints();
        app.UsePublicEndpoints();
        app.UseResourceEndpoints();
        app.UseApiDocumentation();

        await app.StartAsync(TestContext.Current.CancellationToken);

        return app;
    }
}
