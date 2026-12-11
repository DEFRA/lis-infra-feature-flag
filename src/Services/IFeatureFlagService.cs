// <copyright file="IFeatureFlagService.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Services;

using Defra.Livestock.Infra.FeatureFlag.Models.Requests.FeatureFlags;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.FeatureFlags;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Products;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Roles;

public interface IFeatureFlagService
{
    Task<ProductsResponse> GetProducts(
        CancellationToken cancellationToken = default);

    Task<ProductResponse?> GetProduct(
        Guid productId,
        CancellationToken cancellationToken = default);

    Task<RolesResponse> GetRoles(
        CancellationToken cancellationToken = default);

    Task<List<FeatureFlagGroupStatusResult>> GetAll(
        CancellationToken cancellationToken = default);

    Task<FeatureFlagGroupStatusResult> GetFeatureFlagGroupStatus(
        GetFeatureFlagGroupStatus request,
        CancellationToken cancellationToken = default);

    Task<FeatureFlagStatusResult> GetFeatureFlagStatus(
        GetFeatureFlagStatus request,
        CancellationToken cancellationToken = default);
}
