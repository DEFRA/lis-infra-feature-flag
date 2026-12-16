// <copyright file="ServiceCollectionExtensions.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Database;

using Defra.Livestock.Sdk.Storage.Postgres;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddPostgresDatabase(IConfiguration configuration)
        {
            services
                .AddPostgres(configuration)
                .AddPostgresDbContext<PostgresDbContext>(
                    PostgresConnectionType.ReadWrite,
                    options => options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning)))
                .AddPostgresDbContext<ReadOnlyPostgresDbContext>(
                    PostgresConnectionType.ReadOnly,
                    options => options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning)));

            return services;
        }
    }
}
