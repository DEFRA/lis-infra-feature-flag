// <copyright file="ResourceEndpoints.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Api.Endpoints.Resources;

using System.Net.Mime;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Environments;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Flags;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Groups;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Products;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Roles;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Statuses;
using Defra.Livestock.Infra.FeatureFlag.Services;
using Microsoft.AspNetCore.Mvc;
using static Defra.Livestock.Infra.FeatureFlag.Api.Endpoints.Resources.OpenApiMetadata;

/// <summary>
/// Read-only endpoints that return the stored products, roles, environments, groups, flags and statuses.
/// </summary>
public static class ResourceEndpoints
{
    public static void UseResourceEndpoints(this IEndpointRouteBuilder app)
    {
        MapList<ProductsResponse>(app, RouteNames.Product, nameof(RouteNames.Product), GetProducts, GetProductsRoute);
        MapById<ProductResponse>(app, RouteNames.Product, "productId", nameof(RouteNames.Product), GetProduct, GetProductRoute);

        MapList<RolesResponse>(app, RouteNames.Role, nameof(RouteNames.Role), GetRoles, GetRolesRoute);
        MapById<RoleResponse>(app, RouteNames.Role, "roleId", nameof(RouteNames.Role), GetRole, GetRoleRoute);

        MapList<EnvironmentsResponse>(app, RouteNames.Environment, nameof(RouteNames.Environment), GetEnvironments, GetEnvironmentsRoute);
        MapById<EnvironmentResponse>(app, RouteNames.Environment, "environmentId", nameof(RouteNames.Environment), GetEnvironment, GetEnvironmentRoute);

        MapList<FeatureGroupsResponse>(app, RouteNames.Group, nameof(RouteNames.Group), GetGroups, GetGroupsRoute);
        MapById<FeatureGroupResponse>(app, RouteNames.Group, "groupId", nameof(RouteNames.Group), GetGroup, GetGroupRoute);

        MapList<FeatureFlagsResponse>(app, RouteNames.Flag, nameof(RouteNames.Flag), GetFlags, GetFlagsRoute);
        MapById<FeatureFlagResponse>(app, RouteNames.Flag, "flagId", nameof(RouteNames.Flag), GetFlag, GetFlagRoute);

        MapList<FeatureFlagStatusesResponse>(app, RouteNames.Status, nameof(RouteNames.Status), GetStatuses, GetStatusesRoute);
        MapById<FeatureFlagStatusResponse>(app, RouteNames.Status, "statusId", nameof(RouteNames.Status), GetStatus, GetStatusRoute);
    }

    private static void MapList<TResponse>(
        IEndpointRouteBuilder app,
        string route,
        string tag,
        EndpointDescription metadata,
        Delegate handler) =>
        app.MapGet(route, handler)
            .WithName(metadata.Name)
            .WithTags(tag)
            .WithSummary(metadata.Summary)
            .WithDescription(metadata.Description)
            .Produces<TResponse>(StatusCodes.Status200OK, MediaTypeNames.Application.Json);

    private static void MapById<TResponse>(
        IEndpointRouteBuilder app,
        string route,
        string idName,
        string tag,
        EndpointDescription metadata,
        Delegate handler) =>
        app.MapGet($"{route}/{{{idName}:guid}}", handler)
            .WithName(metadata.Name)
            .WithTags(tag)
            .WithSummary(metadata.Summary)
            .WithDescription(metadata.Description)
            .Produces<TResponse>(StatusCodes.Status200OK, MediaTypeNames.Application.Json)
            .ProducesProblem(StatusCodes.Status404NotFound);

    private static IResult OkOrNotFound<TResponse>(TResponse? response)
        where TResponse : class =>
        response is null ? Results.NotFound() : Results.Ok(response);

    private static async Task<IResult> GetProductsRoute(
        [FromServices] IResourceService resourceService,
        CancellationToken cancellationToken = default) =>
        Results.Ok(await resourceService.GetProducts(cancellationToken));

    private static async Task<IResult> GetProductRoute(
        Guid productId,
        [FromServices] IResourceService resourceService,
        CancellationToken cancellationToken = default) =>
        OkOrNotFound(await resourceService.GetProduct(productId, cancellationToken));

    private static async Task<IResult> GetRolesRoute(
        [FromServices] IResourceService resourceService,
        CancellationToken cancellationToken = default) =>
        Results.Ok(await resourceService.GetRoles(cancellationToken));

    private static async Task<IResult> GetRoleRoute(
        Guid roleId,
        [FromServices] IResourceService resourceService,
        CancellationToken cancellationToken = default) =>
        OkOrNotFound(await resourceService.GetRole(roleId, cancellationToken));

    private static async Task<IResult> GetEnvironmentsRoute(
        [FromServices] IResourceService resourceService,
        CancellationToken cancellationToken = default) =>
        Results.Ok(await resourceService.GetEnvironments(cancellationToken));

    private static async Task<IResult> GetEnvironmentRoute(
        Guid environmentId,
        [FromServices] IResourceService resourceService,
        CancellationToken cancellationToken = default) =>
        OkOrNotFound(await resourceService.GetEnvironment(environmentId, cancellationToken));

    private static async Task<IResult> GetGroupsRoute(
        [FromServices] IResourceService resourceService,
        CancellationToken cancellationToken = default) =>
        Results.Ok(await resourceService.GetGroups(cancellationToken));

    private static async Task<IResult> GetGroupRoute(
        Guid groupId,
        [FromServices] IResourceService resourceService,
        CancellationToken cancellationToken = default) =>
        OkOrNotFound(await resourceService.GetGroup(groupId, cancellationToken));

    private static async Task<IResult> GetFlagsRoute(
        [FromServices] IResourceService resourceService,
        CancellationToken cancellationToken = default) =>
        Results.Ok(await resourceService.GetFlags(cancellationToken));

    private static async Task<IResult> GetFlagRoute(
        Guid flagId,
        [FromServices] IResourceService resourceService,
        CancellationToken cancellationToken = default) =>
        OkOrNotFound(await resourceService.GetFlag(flagId, cancellationToken));

    private static async Task<IResult> GetStatusesRoute(
        [FromServices] IResourceService resourceService,
        CancellationToken cancellationToken = default) =>
        Results.Ok(await resourceService.GetStatuses(cancellationToken));

    private static async Task<IResult> GetStatusRoute(
        Guid statusId,
        [FromServices] IResourceService resourceService,
        CancellationToken cancellationToken = default) =>
        OkOrNotFound(await resourceService.GetStatus(statusId, cancellationToken));
}
