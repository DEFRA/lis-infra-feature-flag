// <copyright file="ServiceCollectionExtensionsTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Repositories.Tests;

using Defra.Livestock.Infra.FeatureFlag.Database;
using Defra.Livestock.Infra.FeatureFlag.Repositories.FeatureFlagStatuses;
using Defra.Livestock.Infra.FeatureFlag.Repositories.Products;
using Defra.Livestock.Infra.FeatureFlag.Repositories.Roles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public class ServiceCollectionExtensionsTests
{
    [Fact]
    public void AddRepositories_ShouldRegisterRepositories()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection([])
            .Build();

        services.AddLogging();
        services.AddDbContext<ReadOnlyPostgresDbContext>(options => options.UseInMemoryDatabase(Guid.NewGuid().ToString()));

        var returnedServices = services.AddRepositories(configuration);
        using var provider = services.BuildServiceProvider();

        returnedServices.ShouldBeSameAs(services);
        provider.GetRequiredService<IFeatureFlagStatusRepository>()
            .ShouldBeOfType<FeatureFlagStatusRepository>();
        provider.GetRequiredService<IProductRepository>().ShouldBeOfType<ProductRepository>();
        provider.GetRequiredService<IRoleRepository>().ShouldBeOfType<RoleRepository>();
    }
}
