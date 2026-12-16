// <copyright file="ServiceCollectionExtensionsTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Services.Tests;

using Defra.Livestock.Infra.FeatureFlag.Models;
using Defra.Livestock.Infra.FeatureFlag.Repositories.Environments;
using Defra.Livestock.Infra.FeatureFlag.Repositories.FeatureFlags;
using Defra.Livestock.Infra.FeatureFlag.Repositories.FeatureFlagStatuses;
using Defra.Livestock.Infra.FeatureFlag.Repositories.FeatureGroups;
using Defra.Livestock.Infra.FeatureFlag.Repositories.Products;
using Defra.Livestock.Infra.FeatureFlag.Repositories.Roles;
using Defra.Livestock.Sdk.Api.Strategies.Abstractions.Operations;
using Defra.Livestock.Sdk.Api.Strategies.Operations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NSubstitute;

public class ServiceCollectionExtensionsTests
{
    [Fact]
    public void AddServices_ShouldRegisterServices()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection([])
            .Build();
        var repository = Substitute.For<IFeatureFlagStatusRepository>();
        var logger = Substitute.For<ILogger<FeatureFlagService>>();

        services.AddSingleton(repository);
        services.AddSingleton(Substitute.For<IProductRepository>());
        services.AddSingleton(Substitute.For<IRoleRepository>());
        services.AddSingleton(Substitute.For<IEnvironmentRepository>());
        services.AddSingleton(Substitute.For<IFeatureGroupRepository>());
        services.AddSingleton(Substitute.For<IFeatureFlagRepository>());
        services.AddSingleton(logger);
        services.AddValidators();

        var returnedServices = services.AddServices(configuration);
        using var provider = services.BuildServiceProvider();

        returnedServices.ShouldBeSameAs(services);
        provider.GetRequiredService<IFeatureFlagService>().ShouldBeOfType<FeatureFlagService>();
        provider.GetRequiredService<IResourceService>().ShouldBeOfType<ResourceService>();
        provider.GetRequiredService<IRepoStrategyFactory<FeatureFlagService>>()
            .ShouldBeOfType<RepoStrategyFactory<FeatureFlagService>>();
    }
}
