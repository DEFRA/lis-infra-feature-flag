// <copyright file="ResourceService.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Services;

using Defra.Livestock.Infra.FeatureFlag.Database.Entities;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Environments;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Flags;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Groups;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Products;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Roles;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Statuses;
using Defra.Livestock.Infra.FeatureFlag.Repositories.Environments;
using Defra.Livestock.Infra.FeatureFlag.Repositories.FeatureFlags;
using Defra.Livestock.Infra.FeatureFlag.Repositories.FeatureFlagStatuses;
using Defra.Livestock.Infra.FeatureFlag.Repositories.FeatureGroups;
using Defra.Livestock.Infra.FeatureFlag.Repositories.Products;
using Defra.Livestock.Infra.FeatureFlag.Repositories.Roles;

public class ResourceService(
    IProductRepository productRepository,
    IRoleRepository roleRepository,
    IEnvironmentRepository environmentRepository,
    IFeatureGroupRepository featureGroupRepository,
    IFeatureFlagRepository featureFlagRepository,
    IFeatureFlagStatusRepository featureFlagStatusRepository)
    : IResourceService
{
    public async Task<ProductsResponse> GetProducts(CancellationToken cancellationToken = default) =>
        new()
        {
            Products = [.. (await productRepository.GetAll(cancellationToken)).Select(ToResponse)],
            Links = CollectionLinksFor("product"),
        };

    public async Task<ProductResponse?> GetProduct(Guid productId, CancellationToken cancellationToken = default) =>
        await productRepository.GetById(productId, cancellationToken) is { } product ? ToResponse(product) : null;

    public async Task<RolesResponse> GetRoles(CancellationToken cancellationToken = default) =>
        new()
        {
            Roles = [.. (await roleRepository.GetAll(cancellationToken)).Select(ToResponse)],
            Links = CollectionLinksFor("role"),
        };

    public async Task<RoleResponse?> GetRole(Guid roleId, CancellationToken cancellationToken = default) =>
        await roleRepository.GetById(roleId, cancellationToken) is { } role ? ToResponse(role) : null;

    public async Task<EnvironmentsResponse> GetEnvironments(CancellationToken cancellationToken = default) =>
        new()
        {
            Environments = [.. (await environmentRepository.GetAll(cancellationToken)).Select(ToResponse)],
            Links = CollectionLinksFor("environment"),
        };

    public async Task<EnvironmentResponse?> GetEnvironment(Guid environmentId, CancellationToken cancellationToken = default) =>
        await environmentRepository.GetById(environmentId, cancellationToken) is { } environment ? ToResponse(environment) : null;

    public async Task<FeatureGroupsResponse> GetGroups(CancellationToken cancellationToken = default) =>
        new()
        {
            Groups = [.. (await featureGroupRepository.GetAll(cancellationToken)).Select(ToResponse)],
            Links = CollectionLinksFor("group"),
        };

    public async Task<FeatureGroupResponse?> GetGroup(Guid groupId, CancellationToken cancellationToken = default) =>
        await featureGroupRepository.GetById(groupId, cancellationToken) is { } group ? ToResponse(group) : null;

    public async Task<FeatureFlagsResponse> GetFlags(CancellationToken cancellationToken = default) =>
        new()
        {
            Flags = [.. (await featureFlagRepository.GetAll(cancellationToken)).Select(ToResponse)],
            Links = CollectionLinksFor("flag"),
        };

    public async Task<FeatureFlagResponse?> GetFlag(Guid flagId, CancellationToken cancellationToken = default) =>
        await featureFlagRepository.GetById(flagId, cancellationToken) is { } flag ? ToResponse(flag) : null;

    public async Task<FeatureFlagStatusesResponse> GetStatuses(CancellationToken cancellationToken = default)
    {
        var statuses = await featureFlagStatusRepository.GetList(_ => true, cancellationToken);

        return new FeatureFlagStatusesResponse
        {
            Statuses =
            [
                .. statuses
                    .OrderBy(status => status.Group.Name)
                    .ThenBy(status => status.Flag?.Name)
                    .ThenBy(status => status.Environment?.Name)
                    .ThenBy(status => status.Role?.Name)
                    .Select(ToResponse),
            ],
            Links = CollectionLinksFor("status"),
        };
    }

    public async Task<FeatureFlagStatusResponse?> GetStatus(Guid statusId, CancellationToken cancellationToken = default)
    {
        var statuses = await featureFlagStatusRepository.GetList(status => status.Id == statusId, cancellationToken);

        return statuses.SingleOrDefault() is { } status ? ToResponse(status) : null;
    }

    private static CollectionLinks CollectionLinksFor(string route) =>
        new() { Self = new LinkResource { Href = $"/{route}" } };

    private static LinkResource LinkTo(string route, Guid id) => new() { Href = $"/{route}/{id:D}" };

    private static LinkResource? LinkTo(string route, Guid? id) => id is { } value ? LinkTo(route, value) : null;

    private static ProductResponse ToResponse(Products product) =>
        new()
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Links = new ProductLinks { Self = LinkTo("product", product.Id) },
        };

    private static RoleResponse ToResponse(Roles role) =>
        new()
        {
            Id = role.Id,
            Name = role.Name,
            Description = role.Description,
            Links = new RoleLinks { Self = LinkTo("role", role.Id) },
        };

    private static EnvironmentResponse ToResponse(Environments environment) =>
        new()
        {
            Id = environment.Id,
            Name = environment.Name,
            Description = environment.Description,
            Links = new EnvironmentLinks { Self = LinkTo("environment", environment.Id) },
        };

    private static FeatureGroupResponse ToResponse(FeatureGroups group) =>
        new()
        {
            Id = group.Id,
            Name = group.Name,
            Description = group.Description,
            ProductId = group.ProductId,
            Links = new FeatureGroupLinks
            {
                Self = LinkTo("group", group.Id),
                Product = LinkTo("product", group.ProductId),
            },
        };

    private static FeatureFlagResponse ToResponse(FeatureFlags flag) =>
        new()
        {
            Id = flag.Id,
            Name = flag.Name,
            Description = flag.Description,
            ProductId = flag.ProductId,
            GroupId = flag.GroupId,
            Links = new FeatureFlagLinks
            {
                Self = LinkTo("flag", flag.Id),
                Product = LinkTo("product", flag.ProductId),
                Group = LinkTo("group", flag.GroupId),
            },
        };

    private static FeatureFlagStatusResponse ToResponse(FeatureFlagStatuses status) =>
        new()
        {
            Id = status.Id,
            ProductId = status.ProductId,
            GroupId = status.GroupId,
            FlagId = status.FlagId,
            EnvironmentId = status.EnvironmentId,
            RoleId = status.RoleId,
            ActivationType = status.ActivationType.ToString().ToLowerInvariant(),
            ManualEnabled = status.ManualEnabled,
            ActivateAfter = status.ActivateAfter,
            ExpireAt = status.ExpireAt,
            UpdatedAt = status.UpdatedAt,
            UpdatedBy = status.UpdatedBy,
            Links = new FeatureFlagStatusLinks
            {
                Self = LinkTo("status", status.Id),
                Product = LinkTo("product", status.ProductId),
                Group = LinkTo("group", status.GroupId),
                Flag = LinkTo("flag", status.FlagId),
                Environment = LinkTo("environment", status.EnvironmentId),
                Role = LinkTo("role", status.RoleId),
            },
        };
}
