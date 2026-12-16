// <copyright file="IResourceService.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Services;

using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Environments;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Flags;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Groups;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Products;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Roles;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Statuses;

/// <summary>
/// Reads the stored products, roles, environments, groups, flags and statuses as they are, without evaluating them.
/// </summary>
public interface IResourceService
{
    Task<ProductsResponse> GetProducts(CancellationToken cancellationToken = default);

    Task<ProductResponse?> GetProduct(Guid productId, CancellationToken cancellationToken = default);

    Task<RolesResponse> GetRoles(CancellationToken cancellationToken = default);

    Task<RoleResponse?> GetRole(Guid roleId, CancellationToken cancellationToken = default);

    Task<EnvironmentsResponse> GetEnvironments(CancellationToken cancellationToken = default);

    Task<EnvironmentResponse?> GetEnvironment(Guid environmentId, CancellationToken cancellationToken = default);

    Task<FeatureGroupsResponse> GetGroups(CancellationToken cancellationToken = default);

    Task<FeatureGroupResponse?> GetGroup(Guid groupId, CancellationToken cancellationToken = default);

    Task<FeatureFlagsResponse> GetFlags(CancellationToken cancellationToken = default);

    Task<FeatureFlagResponse?> GetFlag(Guid flagId, CancellationToken cancellationToken = default);

    Task<FeatureFlagStatusesResponse> GetStatuses(CancellationToken cancellationToken = default);

    Task<FeatureFlagStatusResponse?> GetStatus(Guid statusId, CancellationToken cancellationToken = default);
}
