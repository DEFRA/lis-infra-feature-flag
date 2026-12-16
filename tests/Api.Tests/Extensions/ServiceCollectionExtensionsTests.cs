// <copyright file="ServiceCollectionExtensionsTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Api.Tests.Extensions;

using Defra.Livestock.Infra.FeatureFlag.Api.Extensions;
using Defra.Livestock.Infra.FeatureFlag.Api.Middleware;
using Defra.Livestock.Infra.FeatureFlag.Api.Middleware.Headers;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ServiceCollectionExtensions = Defra.Livestock.Infra.FeatureFlag.Api.Extensions.ServiceCollectionExtensions;

public class ServiceCollectionExtensionsTests
{
    [Fact]
    public void AddRequests_Registers_Services()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?> { { "ServiceApiKey", "test" }, })
            .Build();

        // Act
        services.AddLogging();
        services.AddRequests(configuration);

        var serviceProvider = services.BuildServiceProvider();

        // Assert
        ServiceCollectionExtensions.ApiKey.ShouldBe("test");

        serviceProvider.GetService<ApiKeyValidationMiddleware>().ShouldNotBeNull();
        serviceProvider.GetService<CorrelationIdValidationMiddleware>().ShouldNotBeNull();
    }

    [Fact]
    public async Task AddRequests_ShouldKeepItsApiKey_WhenAddRequestsIsCalledAgain()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddRequests(BuildConfiguration("first"));
        new ServiceCollection().AddRequests(BuildConfiguration("second"));
        using var provider = services.BuildServiceProvider();
        var middleware = provider.GetRequiredService<ApiKeyValidationMiddleware>();
        var context = new DefaultHttpContext();
        context.SetEndpoint(new Endpoint(null, new EndpointMetadataCollection(), "endpoint"));
        context.Request.Headers[RequestHeaderNames.ApiKey] = "first";
        var nextCalled = false;

        await middleware.InvokeAsync(context, _ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });

        nextCalled.ShouldBeTrue();
    }

    [Fact]
    public void AddRequests_WithoutApiKey_ThrowsException()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .Build();

        // Act
        var exception = Should.Throw<ArgumentException>(() => services.AddRequests(configuration));

        // Assert
        exception.Message.ShouldContain("ServiceApiKey configuration value is missing or empty");
    }

    [Fact]
    public void UseRequests_Adds_Middlewares_To_Pipeline()
    {
        // Arrange
        var builder = WebApplication.CreateBuilder();
        builder.Configuration["ServiceApiKey"] = "test";
        builder.Services.AddRequests(builder.Configuration);
        var app = builder.Build();

        // Act & Assert
        Should.NotThrow(app.UseRequests);
    }

    private static IConfigurationRoot BuildConfiguration(string apiKey) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["ServiceApiKey"] = apiKey })
            .Build();
}
