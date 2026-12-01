// <copyright file="ServiceCollectionExtensions.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Models;

using Defra.Livestock.Infra.FeatureFlag.Models.Requests.FeatureFlags;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddValidators()
        {
            services.AddValidatorsFromAssemblyContaining<GetFeatureFlagStatus>();

            return services;
        }
    }
}
