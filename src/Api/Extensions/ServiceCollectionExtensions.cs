// <copyright file="ServiceCollectionExtensions.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Api.Extensions;

using Defra.Livestock.Infra.FeatureFlag.Api.Middleware;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

public static class ServiceCollectionExtensions
{
    public static string? ApiKey { get; private set; }

    public static IServiceCollection AddRequests(this IServiceCollection services, IConfigurationRoot config)
    {
        var apiKey = config.GetValue<string>("ServiceApiKey");
        ApiKey = apiKey;

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new ArgumentException("ServiceApiKey configuration value is missing or empty");
        }

        // Capture the key rather than reading the static property, so a later AddRequests call cannot change it.
        services.AddTransient<ApiKeyValidationMiddleware>(sp =>
            new ApiKeyValidationMiddleware(apiKey, sp.GetRequiredService<ILogger<ApiKeyValidationMiddleware>>()));

        services.AddTransient<CorrelationIdValidationMiddleware>();

        return services;
    }

    public static void UseRequests(this WebApplication app)
    {
        app.UseMiddleware<ApiKeyValidationMiddleware>();
        app.UseMiddleware<CorrelationIdValidationMiddleware>();
    }
}
