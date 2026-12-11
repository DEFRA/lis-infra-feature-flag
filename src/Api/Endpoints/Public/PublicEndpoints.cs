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
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Roles;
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
                RouteNames.Product,
                GetProductsRoute)
            .WithName(OpenApiMetadata.GetProductsRoute.Name)
            .WithTags(nameof(RouteNames.Product))
            .WithSummary(OpenApiMetadata.GetProductsRoute.Summary)
            .WithDescription(OpenApiMetadata.GetProductsRoute.Description)
            .Produces<ProductsResponse>(StatusCodes.Status200OK, MediaTypeNames.Application.Json)
            .ProducesProblem(StatusCodes.Status404NotFound);

        app.MapGet(
                RouteNames.Product + $"/{{productId:guid}}",
                GetProductRoute)
            .WithName(OpenApiMetadata.GetProductRoute.Name)
            .WithTags(nameof(RouteNames.Product))
            .WithSummary(OpenApiMetadata.GetProductRoute.Summary)
            .WithDescription(OpenApiMetadata.GetProductRoute.Description)
            .Produces<ProductResponse>(StatusCodes.Status200OK, MediaTypeNames.Application.Json)
            .ProducesProblem(StatusCodes.Status404NotFound);

        app.MapGet(
                RouteNames.Roles,
                GetRolesRoute)
            .WithName(OpenApiMetadata.GetRolesRoute.Name)
            .WithTags(nameof(RouteNames.Roles))
            .WithSummary(OpenApiMetadata.GetRolesRoute.Summary)
            .WithDescription(OpenApiMetadata.GetRolesRoute.Description)
            .Produces<RolesResponse>(StatusCodes.Status200OK, MediaTypeNames.Application.Json);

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
            .AddEndpointFilter<RequestHeaderMappingFilter<GetFeatureFlagGroupStatus>>()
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
            .AddEndpointFilter<RequestHeaderMappingFilter<GetFeatureFlagStatus>>()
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
                new ServiceOperationResponse
                {
                    Name = "GetServiceHealth",
                    Method = HttpMethods.Get,
                    Href = "/health",
                    Description = "Health check endpoint",
                },
                new ServiceOperationResponse
                {
                    Name = "GetProducts",
                    Method = HttpMethods.Get,
                    Href = "/product",
                    Description = "Lists all products",
                },
                new ServiceOperationResponse
                {
                    Name = "GetProduct",
                    Method = HttpMethods.Get,
                    Href = "/product/{productId}",
                    Description = "Gets product details by id",
                },
                new ServiceOperationResponse
                {
                    Name = "GetRoles",
                    Method = HttpMethods.Get,
                    Href = "/roles",
                    Description = "Lists all roles",
                },
                new ServiceOperationResponse
                {
                    Name = "GetAllFeatureFlags",
                    Method = HttpMethods.Get,
                    Href = "/evaluate",
                    Description = "Gets feature flag statuses for all groups",
                },
                new ServiceOperationResponse
                {
                    Name = "GetFeatureFlagGroupStatus",
                    Method = HttpMethods.Get,
                    Href = "/evaluate/{groupName}",
                    Description = "Gets feature flag statuses for a group",
                },
                new ServiceOperationResponse
                {
                    Name = "GetFeatureFlagStatus",
                    Method = HttpMethods.Get,
                    Href = "/evaluate/{groupName}/{flagName}",
                    Description = "Gets feature flag status for a flag in a group",
                },
            ],
            Links = new CollectionLinks
            {
                Self = new LinkResource { Href = "/" },
            },
        };

        return Task.FromResult(Results.Ok(result));
    }

    private static async Task<IResult> GetProductsRoute(
        [FromServices] IFeatureFlagService featureFlagService,
        CancellationToken cancellationToken = default)
    {
        var result = await featureFlagService.GetProducts(cancellationToken);

        return Results.Ok(result);
    }

    private static async Task<IResult> GetProductRoute(
        Guid productId,
        [FromServices] IFeatureFlagService featureFlagService,
        CancellationToken cancellationToken = default)
    {
        var result = await featureFlagService.GetProduct(productId, cancellationToken);

        return result is null ? Results.NotFound() : Results.Ok(result);
    }

    private static async Task<IResult> GetRolesRoute(
        [FromServices] IFeatureFlagService featureFlagService,
        CancellationToken cancellationToken = default)
    {
        var result = await featureFlagService.GetRoles(cancellationToken);

        return Results.Ok(result);
    }

    private static async Task<IResult> GetAllFeatureFlagsRoute(
        [FromServices] IFeatureFlagService featureFlagService,
        CancellationToken cancellationToken = default)
    {
        var result = await featureFlagService.GetAll(
            cancellationToken);

        return Results.Ok(result);
    }

    private static async Task<IResult> GetFeatureFlagGroupStatusRoute(
        [AsParameters] GetFeatureFlagGroupStatus request,
        [FromServices] IFeatureFlagService featureFlagService,
        CancellationToken cancellationToken = default)
    {
        var result = await featureFlagService.GetFeatureFlagGroupStatus(
            request,
            cancellationToken);

        return Results.Ok(result);
    }

    private static async Task<IResult> GetFeatureFlagStatusRoute(
        [AsParameters] GetFeatureFlagStatus request,
        [FromServices] IFeatureFlagService featureFlagService,
        CancellationToken cancellationToken = default)
    {
        var result = await featureFlagService.GetFeatureFlagStatus(
            request,
            cancellationToken);

        return Results.Ok(result);
    }
}
