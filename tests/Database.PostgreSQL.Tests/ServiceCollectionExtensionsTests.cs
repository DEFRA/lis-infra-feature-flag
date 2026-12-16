// <copyright file="ServiceCollectionExtensionsTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Database.PostgreSQL.Tests;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public class ServiceCollectionExtensionsTests
{
    [Fact]
    public void AddPostgresDatabase_ShouldRegisterContextsOnTheirConnectionPools()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["Postgres:ReadWriteConnectionString"] = "Host=localhost;Database=feature_flags;Username=test;Password=test",
                    ["Postgres:ReadOnlyConnectionString"] = "Host=localhost;Database=feature_flags_read;Username=test;Password=test",
                })
            .Build();
        var services = new ServiceCollection();

        var returnedServices = services.AddPostgresDatabase(configuration);
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var readWriteContext = scope.ServiceProvider.GetRequiredService<PostgresDbContext>();
        var readOnlyContext = scope.ServiceProvider.GetRequiredService<ReadOnlyPostgresDbContext>();

        returnedServices.ShouldBeSameAs(services);
        readWriteContext.Database.GetDbConnection().Database.ShouldBe("feature_flags");
        readWriteContext.ChangeTracker.QueryTrackingBehavior.ShouldBe(QueryTrackingBehavior.TrackAll);
        readOnlyContext.Database.GetDbConnection().Database.ShouldBe("feature_flags_read");
        readOnlyContext.ChangeTracker.QueryTrackingBehavior.ShouldBe(QueryTrackingBehavior.NoTracking);
    }
}
