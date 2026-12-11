// <copyright file="RoleRepositoryTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Repositories.Tests;

using Defra.Livestock.Infra.FeatureFlag.Database;
using Defra.Livestock.Infra.FeatureFlag.Database.Entities;
using Defra.Livestock.Infra.FeatureFlag.Repositories.Roles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NSubstitute;

public class RoleRepositoryTests
{
    [Fact]
    public async Task GetAll_ShouldReturnRolesOrderedByName()
    {
        var databaseName = Guid.NewGuid().ToString();
        await using (var writeContext = new PostgresDbContext(
            new DbContextOptionsBuilder<PostgresDbContext>().UseInMemoryDatabase(databaseName).Options))
        {
            await writeContext.Roles.AddRangeAsync(
                new Roles { Id = Guid.NewGuid(), Name = "viewer", Description = "Read-only access" },
                new Roles { Id = Guid.NewGuid(), Name = "admin" });
            await writeContext.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        await using var readOnlyContext = new ReadOnlyPostgresDbContext(
            new DbContextOptionsBuilder<ReadOnlyPostgresDbContext>().UseInMemoryDatabase(databaseName).Options);
        var sut = new RoleRepository(readOnlyContext, Substitute.For<ILogger<RoleRepository>>());

        var result = await sut.GetAll(TestContext.Current.CancellationToken);

        result.Select(role => role.Name).ShouldBe(["admin", "viewer"]);
        result[1].Description.ShouldBe("Read-only access");
    }
}
