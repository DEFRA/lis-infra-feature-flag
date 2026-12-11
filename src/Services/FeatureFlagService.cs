// <copyright file="FeatureFlagService.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Services;

using Defra.Livestock.Infra.FeatureFlag.Database.Entities;
using Defra.Livestock.Infra.FeatureFlag.Database.Extensions;
using Defra.Livestock.Infra.FeatureFlag.Models.Requests.FeatureFlags;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.FeatureFlags;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.FeatureFlags.Common;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Products;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Roles;
using Defra.Livestock.Infra.FeatureFlag.Repositories.FeatureFlagStatuses;
using Defra.Livestock.Infra.FeatureFlag.Repositories.Products;
using Defra.Livestock.Infra.FeatureFlag.Repositories.Roles;
using Defra.Livestock.Infra.FeatureFlag.Services.Filters;
using Defra.Livestock.Infra.FeatureFlag.Services.Models;
using Defra.Livestock.Sdk.Api.Strategies.Abstractions.Extensions;
using Defra.Livestock.Sdk.Api.Strategies.Abstractions.Operations;
using Defra.Livestock.Sdk.Api.Strategies.Operations;
using FluentValidation;
using Microsoft.Extensions.Logging;

public class FeatureFlagService : IFeatureFlagService
{
    private readonly IFeatureFlagStatusRepository featureFlagStatusRepository;
    private readonly IProductRepository productRepository;
    private readonly IRoleRepository roleRepository;
    private readonly IRepoStrategyFactory<FeatureFlagService> strategyFactory;
    private readonly IValidator<GetFeatureFlagGroupStatus> getFeatureFlagGroupStatusValidator;
    private readonly IValidator<GetFeatureFlagStatus> getFeatureFlagStatusValidator;

    public FeatureFlagService(
        IFeatureFlagStatusRepository featureFlagStatusRepository,
        IProductRepository productRepository,
        IRoleRepository roleRepository,
        IRepoStrategyFactory<FeatureFlagService> strategyFactory,
        IValidator<GetFeatureFlagGroupStatus> getFeatureFlagGroupStatusValidator,
        IValidator<GetFeatureFlagStatus> getFeatureFlagStatusValidator,
        ILogger<FeatureFlagService> logger)
    {
        this.featureFlagStatusRepository = featureFlagStatusRepository;
        this.productRepository = productRepository;
        this.roleRepository = roleRepository;
        this.strategyFactory = strategyFactory;
        this.getFeatureFlagGroupStatusValidator = getFeatureFlagGroupStatusValidator;
        this.getFeatureFlagStatusValidator = getFeatureFlagStatusValidator;

        strategyFactory
            .WithDefaultEntityDescription("Feature flag statuses")
            .WithDefaultLogger(logger);
    }

    public async Task<ProductsResponse> GetProducts(CancellationToken cancellationToken = default)
    {
        var products = await productRepository.GetAll(cancellationToken);

        return new ProductsResponse
        {
            Products =
            [
                .. products.Select(product => new ProductResponse
                {
                    Id = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    Links = new ProductLinks { Self = new LinkResource { Href = $"/product/{product.Id:D}" }, },
                })
            ],
            Links = new CollectionLinks
            {
                Self = new LinkResource { Href = "/product" },
            },
        };
    }

    public async Task<ProductResponse?> GetProduct(Guid productId, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetById(productId, cancellationToken);

        if (product is null)
        {
            return null;
        }

        return new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Links = new ProductLinks
            {
                Self = new LinkResource { Href = $"/product/{product.Id:D}" },
            },
        };
    }

    public async Task<RolesResponse> GetRoles(CancellationToken cancellationToken = default)
    {
        var roles = await roleRepository.GetAll(cancellationToken);

        return new RolesResponse
        {
            Roles =
            [
                .. roles.Select(role => new RoleResponse
                {
                    Id = role.Id,
                    Name = role.Name,
                    Description = role.Description,
                }),
            ],
            Links = new CollectionLinks
            {
                Self = new LinkResource { Href = "/roles" },
            },
        };
    }

    public async Task<List<FeatureFlagGroupStatusResult>> GetAll(CancellationToken cancellationToken = default)
        => await strategyFactory.BuildGetListStrategy<FeatureFlagStatuses>()
            .WithActionDescription("Get all feature flag statuses")
            .WithRepository(featureFlagStatusRepository)
            .WithCancellationToken(cancellationToken)
            .WithEntityFilter(_ => true)
            .ExecuteAndTransform<List<FeatureFlagGroupStatusResult>>(statuses =>
                statuses
                    .Where(status => status.Group?.Name != null)
                    .GroupBy(status => status.Group.Name)
                    .Select(groupStatuses =>
                    {
                        var allStatusesForGroup = groupStatuses.ToList();
                        var groupStatusRows = allStatusesForGroup.Where(status => status.Flag == null).ToList();
                        var groupEnabled = groupStatusRows.Any(status => status.IsFlagActive());
                        var featureStatuses = allStatusesForGroup
                            .Where(status => status.Flag?.Name != null)
                            .GroupBy(status => status.Flag!.Name)
                            .Select(featureGroup => new FeatureFlagStatus
                            {
                                FlagName = featureGroup.Key,
                                FlagEnabled = groupEnabled && featureGroup.Any(status => status.IsFlagActive()),
                            })
                            .OrderBy(status => status.FlagName)
                            .ToList();

                        return new FeatureFlagGroupStatusResult
                        {
                            GroupName = groupStatuses.Key,
                            GroupEnabled = groupEnabled,
                            Features = featureStatuses,
                            Success = groupStatusRows.Count > 0,
                        };
                    })
                    .OrderBy(result => result.GroupName)
                    .ToList());

    public async Task<FeatureFlagGroupStatusResult> GetFeatureFlagGroupStatus(GetFeatureFlagGroupStatus request, CancellationToken cancellationToken = default)
    {
        var featureFlagStatusFilter =
            FilterLibrary.Data.ProductSpecificFilter(request.ProductName)
                .AndAlso(FilterLibrary.Data.GroupWithProductSpecificFilter(request.GroupName, request.ProductName));

        return await strategyFactory.BuildGetListStrategy<FeatureFlagStatuses>()
            .WithActionDescription("Get feature flag group status")
            .WithRepository(featureFlagStatusRepository)
            .WithCancellationToken(cancellationToken)
            .WithRequestValidation(() => getFeatureFlagGroupStatusValidator.ValidateAsync(request, cancellationToken))
            .WithEntityFilter(featureFlagStatusFilter)
            .ExecuteAndTransform<FeatureFlagGroupStatusResult>(statuses =>
            {
                var featureGroupAndFlagStatuses = GetFeatureGroupAndFlagStatuses(statuses, request.EnvironmentName);

                return new FeatureFlagGroupStatusResult()
                {
                    GroupName = request.GroupName,
                    GroupEnabled = featureGroupAndFlagStatuses.IsGroupEnabled,
                    Features = GetEffectiveFeatureFlagStatuses(featureGroupAndFlagStatuses),
                    Success = featureGroupAndFlagStatuses.HasGroupStatus,
                };
            });
    }

    public async Task<FeatureFlagStatusResult> GetFeatureFlagStatus(GetFeatureFlagStatus request, CancellationToken cancellationToken = default)
    {
        var featureFlagStatusFilter =
            FilterLibrary.Data.ProductSpecificFilter(request.ProductName)
                .AndAlso(FilterLibrary.Data.GroupWithProductSpecificFilter(request.GroupName, request.ProductName))
                .AndAlso(FilterLibrary.Data.FlagAgnosticAndSpecificFilter(request.FlagName));

        return await strategyFactory.BuildGetListStrategy<FeatureFlagStatuses>()
            .WithActionDescription("Get feature flag status")
            .WithRepository(featureFlagStatusRepository)
            .WithCancellationToken(cancellationToken)
            .WithRequestValidation(() => getFeatureFlagStatusValidator.ValidateAsync(request, cancellationToken))
            .WithEntityFilter(featureFlagStatusFilter)
            .ExecuteAndTransform<FeatureFlagStatusResult>(statuses =>
            {
                var featureGroupAndFlagStatuses =
                    GetFeatureGroupAndFlagStatuses(statuses, request.EnvironmentName, request.FlagName);

                var effectiveFeatureFlagStatuses =
                    GetEffectiveFeatureFlagStatuses(featureGroupAndFlagStatuses).SingleOrDefault();

                return new FeatureFlagStatusResult()
                {
                    FlagName = request.FlagName,
                    FlagEnabled = effectiveFeatureFlagStatuses?.FlagEnabled ?? false,
                    Success = featureGroupAndFlagStatuses.GetHasFlagWithName(request.FlagName),
                };
            });
    }

    private static FeatureGroupAndFlagStatuses GetFeatureGroupAndFlagStatuses(
        List<FeatureFlagStatuses> statuses,
        string? environmentName,
        string? flagName = null)
    {
        return new FeatureGroupAndFlagStatuses
        {
            EnvironmentAgnosticGroupStatus = statuses.SingleOrDefault(FilterLibrary.GroupStatusSelect.EnvironmentAgnosticGroupStatus()),
            EnvironmentSpecificGroupStatus = statuses.SingleOrDefault(FilterLibrary.GroupStatusSelect.EnvironmentSpecificGroupStatus(environmentName)),
            FeatureFlagStatuses = flagName != null
                ? [.. statuses.Where(FilterLibrary.FlagStatusSelect.SpecificFlag(flagName))]
                : [.. statuses.Where(FilterLibrary.FlagStatusSelect.AllFlags())],
        };
    }

    private static List<FeatureFlagStatus> GetEffectiveFeatureFlagStatuses(FeatureGroupAndFlagStatuses statuses)
    {
        if (!statuses.IsGroupEnabled)
        {
            return [];
        }

        var statusesForSpecificAndAgnosticEnvironment = statuses.GetUniqueFeatureFlagNames().Select(flagName =>
                (statuses.EnvironmentSpecificGroupStatus.IsFlagActive()
                    ? statuses.FeatureFlagStatuses.SingleOrDefault(featureFlagStatus =>
                        flagName != null &&
                        featureFlagStatus.Flag != null &&
                        featureFlagStatus.EnvironmentId != null &&
                        featureFlagStatus.Flag.Name == flagName &&
                        statuses.EnvironmentSpecificGroupStatus != null &&
                        featureFlagStatus.EnvironmentId ==
                        statuses.EnvironmentSpecificGroupStatus.EnvironmentId)
                    : null) ??
                (statuses.EnvironmentAgnosticGroupStatus.IsFlagActive()
                    ? statuses.FeatureFlagStatuses.SingleOrDefault(featureFlagStatus =>
                        flagName != null &&
                        featureFlagStatus.Flag != null &&
                        featureFlagStatus.Flag.Name == flagName &&
                        featureFlagStatus.Environment == null)
                    : null))
            .Where(featureFlagStatus => featureFlagStatus != null)
            .Select(featureFlagStatus => new FeatureFlagStatus()
            {
                FlagName = featureFlagStatus!.Flag!.Name,
                FlagEnabled = featureFlagStatus.IsFlagActive(),
            })
            .ToList();

        var statusesForOtherEnvironments =
            statuses.GetUniqueFeatureFlagNames().Where(flagName =>
                    flagName != null &&
                    statusesForSpecificAndAgnosticEnvironment.All(status => status.FlagName != flagName) &&
                    statuses.GetHasFlagWithName(flagName))
                .Select(flagName => new FeatureFlagStatus() { FlagName = flagName!, FlagEnabled = false });

        return statusesForSpecificAndAgnosticEnvironment.Concat(statusesForOtherEnvironments)
            .OrderBy(status => status.FlagName).ToList();
    }
}
