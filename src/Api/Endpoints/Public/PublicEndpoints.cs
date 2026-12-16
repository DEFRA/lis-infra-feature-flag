// <copyright file="PublicEndpoints.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Api.Endpoints.Public;

using System.Net.Mime;
using Defra.Livestock.Infra.FeatureFlag.Api.Filters;
using Defra.Livestock.Infra.FeatureFlag.Api.MetaData;
using Defra.Livestock.Infra.FeatureFlag.Models.Requests.FeatureFlags;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.FeatureFlags;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Products;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Root;
using Defra.Livestock.Infra.FeatureFlag.Services;
using Microsoft.AspNetCore.Mvc;

public static class PublicEndpoints
{
    public static void UsePublicEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(
                RouteNames.Root,
                GetRootRoute)
            .WithName(OpenApiMetadata.GetRootRoute.Name)
            .WithTags(nameof(RouteNames.Root))
            .WithSummary(OpenApiMetadata.GetRootRoute.Summary)
            .WithDescription(OpenApiMetadata.GetRootRoute.Description)
            .WithMetadata(new IgnoreCorrelationIdCheck())
            .WithMetadata(new IgnoreApiKeyCheck())
            .Produces<ServiceRootResponse>(StatusCodes.Status200OK, MediaTypeNames.Application.Json)
            .ProducesProblem(StatusCodes.Status404NotFound);

        app.MapGet(
                RouteNames.Evaluate,
                GetAllFeatureFlagsRoute)
            .WithName(OpenApiMetadata.GetAllFeatureFlagsRoute.Name)
            .WithTags(nameof(RouteNames.Evaluate))
            .WithSummary(OpenApiMetadata.GetAllFeatureFlagsRoute.Summary)
            .WithDescription(OpenApiMetadata.GetAllFeatureFlagsRoute.Description)
            .Produces<List<FeatureFlagGroupStatusResult>>(StatusCodes.Status200OK, MediaTypeNames.Application.Json)
            .ProducesProblem(StatusCodes.Status404NotFound);

        app.MapGet(
                RouteNames.Evaluate + $"/{{groupName}}",
                GetFeatureFlagGroupStatusRoute)
            .WithName(OpenApiMetadata.GetFeatureFlagGroupStatusRoute.Name)
            .WithTags(nameof(RouteNames.Evaluate))
            .WithSummary(OpenApiMetadata.GetFeatureFlagGroupStatusRoute.Summary)
            .WithDescription(OpenApiMetadata.GetFeatureFlagGroupStatusRoute.Description)
            .WithRequestHeaderMapping<GetFeatureFlagGroupStatus>()
            .AddEndpointFilter<ValidationFilter<GetFeatureFlagGroupStatus>>()
            .Produces<FeatureFlagGroupStatusResult>(StatusCodes.Status200OK, MediaTypeNames.Application.Json)
            .ProducesProblem(StatusCodes.Status404NotFound);

        app.MapGet(
                RouteNames.Evaluate + $"/{{groupName}}/{{flagName}}",
                GetFeatureFlagStatusRoute)
            .WithName(OpenApiMetadata.GetFeatureFlagStatusRoute.Name)
            .WithTags(nameof(RouteNames.Evaluate))
            .WithSummary(OpenApiMetadata.GetFeatureFlagStatusRoute.Summary)
            .WithDescription(OpenApiMetadata.GetFeatureFlagStatusRoute.Description)
            .WithRequestHeaderMapping<GetFeatureFlagStatus>()
            .AddEndpointFilter<ValidationFilter<GetFeatureFlagStatus>>()
            .Produces<FeatureFlagStatusResult>(StatusCodes.Status200OK, MediaTypeNames.Application.Json)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static Task<IResult> GetRootRoute()
    {
        var result = new ServiceRootResponse
        {
            Name = "LIS Feature Flag Service",
            Operations =
            [
                CreateGetResponse("GetServiceHealth", "/health", "Health check endpoint"),
                CreateGetResponse("GetProducts", "/product", "Lists all products"),
                CreateGetResponse("GetProduct", "/product/{productId}", "Gets a product by id"),
                CreateGetResponse("GetRoles", "/role", "Lists all roles"),
                CreateGetResponse("GetRole", "/role/{roleId}", "Gets a role by id"),
                CreateGetResponse("GetEnvironments", "/environment", "Lists all environments"),
                CreateGetResponse("GetEnvironment", "/environment/{environmentId}", "Gets an environment by id"),
                CreateGetResponse("GetGroups", "/group", "Lists all feature groups"),
                CreateGetResponse("GetGroup", "/group/{groupId}", "Gets a feature group by id"),
                CreateGetResponse("GetFlags", "/flag", "Lists all feature flags"),
                CreateGetResponse("GetFlag", "/flag/{flagId}", "Gets a feature flag by id"),
                CreateGetResponse("GetStatuses", "/status", "Lists all stored feature flag status rows"),
                CreateGetResponse("GetStatus", "/status/{statusId}", "Gets a stored feature flag status row by id"),
                CreateGetResponse("GetAllFeatureFlags", "/evaluate", "Gets feature flag statuses for all groups"),
                CreateGetResponse("GetFeatureFlagGroupStatus", "/evaluate/{groupName}", "Gets feature flag statuses for a group"),
                CreateGetResponse("GetFeatureFlagStatus", "/evaluate/{groupName}/{flagName}", "Gets feature flag status for a flag in a group"),
            ],
            Links = new CollectionLinks
            {
                Self = new LinkResource { Href = "/" },
            },
        };

        return Task.FromResult(Results.Ok(result));
    }

    private static ServiceOperationResponse CreateGetResponse(string operationName, string path, string description)
    {
        return new ServiceOperationResponse
        {
            Name = operationName,
            Method = HttpMethods.Get,
            Href = path,
            Description = description,
        };
    }

    private static async Task<IResult> GetAllFeatureFlagsRoute([FromServices] IFeatureFlagService featureFlagService, CancellationToken cancellationToken = default)
    {
        return Results.Ok(await featureFlagService.GetAll(cancellationToken));
    }

    private static async Task<IResult> GetFeatureFlagGroupStatusRoute(
        [AsParameters] GetFeatureFlagGroupStatus request,
        [FromServices] IFeatureFlagService featureFlagService,
        CancellationToken cancellationToken = default)
    {
        return Results.Ok(await featureFlagService.GetFeatureFlagGroupStatus(request, cancellationToken));
    }

    private static async Task<IResult> GetFeatureFlagStatusRoute(
        [AsParameters] GetFeatureFlagStatus request,
        [FromServices] IFeatureFlagService featureFlagService,
        CancellationToken cancellationToken = default)
    {
        return Results.Ok(await featureFlagService.GetFeatureFlagStatus(request, cancellationToken));
    }
}
