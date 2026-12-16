// <copyright file="ServiceCollectionExtensions.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Repositories;

using Defra.Livestock.Infra.FeatureFlag.Repositories.Environments;
using Defra.Livestock.Infra.FeatureFlag.Repositories.FeatureFlags;
using Defra.Livestock.Infra.FeatureFlag.Repositories.FeatureFlagStatuses;
using Defra.Livestock.Infra.FeatureFlag.Repositories.FeatureGroups;
using Defra.Livestock.Infra.FeatureFlag.Repositories.Products;
using Defra.Livestock.Infra.FeatureFlag.Repositories.Roles;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddRepositories(IConfigurationRoot configuration)
        {
            services.AddTransient<IFeatureFlagStatusRepository, FeatureFlagStatusRepository>();
            services.AddTransient<IProductRepository, ProductRepository>();
            services.AddTransient<IRoleRepository, RoleRepository>();
            services.AddTransient<IEnvironmentRepository, EnvironmentRepository>();
            services.AddTransient<IFeatureGroupRepository, FeatureGroupRepository>();
            services.AddTransient<IFeatureFlagRepository, FeatureFlagRepository>();

            return services;
        }
    }
}
