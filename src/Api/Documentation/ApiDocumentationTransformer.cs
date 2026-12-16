// <copyright file="ApiDocumentationTransformer.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Api.Documentation;

using System.Text.Json.Nodes;
using Defra.Livestock.Infra.FeatureFlag.Api.MetaData;
using Defra.Livestock.Infra.FeatureFlag.Api.Middleware.Headers;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

/// <summary>
/// Adds the headers the middleware and filters require, which the OpenAPI generator cannot infer, so the
/// documentation and the Scalar "Try it" panel send them.
/// </summary>
public sealed class ApiDocumentationTransformer : IOpenApiDocumentTransformer, IOpenApiOperationTransformer
{
    public const string ApiKeySchemeName = "ApiKey";

    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        document.Info.Title = "LIS Feature Flag Service";
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes[ApiKeySchemeName] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.ApiKey,
            Name = RequestHeaderNames.ApiKey,
            In = ParameterLocation.Header,
            Description = "The service API key.",
        };

        return Task.CompletedTask;
    }

    public Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
    {
        var metadata = context.Description.ActionDescriptor.EndpointMetadata;

        if (!metadata.OfType<IgnoreApiKeyCheck>().Any())
        {
            operation.Security ??= [];
            operation.Security.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(ApiKeySchemeName, context.Document)] = [],
            });
        }

        if (!metadata.OfType<IgnoreCorrelationIdCheck>().Any())
        {
            AddHeader(operation, RequestHeaderNames.CorrelationId, required: true, "Correlation id for the request.", "local-request");
        }

        if (metadata.OfType<MapsRequestHeaders>().Any())
        {
            AddHeader(operation, RequestHeaderNames.ProductName, required: true, "Product name.", "LIS");
            AddHeader(operation, RequestHeaderNames.EnvironmentName, required: true, "Environment name.", "dev");
            AddHeader(operation, RequestHeaderNames.RoleName, required: false, "Role name. Leave out to use the all-roles statuses only.", "keeper");
        }

        return Task.CompletedTask;
    }

    private static void AddHeader(OpenApiOperation operation, string name, bool required, string description, string example)
    {
        operation.Parameters ??= [];
        operation.Parameters.Add(new OpenApiParameter
        {
            Name = name,
            In = ParameterLocation.Header,
            Required = required,
            Description = description,
            Schema = new OpenApiSchema { Type = JsonSchemaType.String },
            Example = JsonValue.Create(example),
        });
    }
}
