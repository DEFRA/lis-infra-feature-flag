// <copyright file="ApiDocumentationExtensions.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Api.Documentation;

using Defra.Livestock.Infra.FeatureFlag.Api.MetaData;
using Microsoft.AspNetCore.Builder;
using Scalar.AspNetCore;

public static class ApiDocumentationExtensions
{
    /// <summary>
    /// The setting that serves the OpenAPI document at /openapi/v1.json and the Scalar UI at /scalar. Off unless set.
    /// </summary>
    public const string EnabledSetting = "ApiDocs:Enabled";

    public static IServiceCollection AddApiDocumentation(this IServiceCollection services) =>
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer<ApiDocumentationTransformer>();
            options.AddOperationTransformer<ApiDocumentationTransformer>();
        });

    public static void UseApiDocumentation(this WebApplication app)
    {
        if (!app.Configuration.GetValue<bool>(EnabledSetting))
        {
            return;
        }

        // The browser does not send the API key or correlation id when it loads the docs.
        app.MapOpenApi()
            .WithMetadata(new IgnoreApiKeyCheck(), new IgnoreCorrelationIdCheck())
            .ExcludeFromDescription();

        app.MapScalarApiReference(options => options
                .WithTitle("LIS Feature Flag Service")
                .AddPreferredSecuritySchemes(ApiDocumentationTransformer.ApiKeySchemeName))
            .WithMetadata(new IgnoreApiKeyCheck(), new IgnoreCorrelationIdCheck());
    }
}
