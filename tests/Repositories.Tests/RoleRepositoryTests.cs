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
    private static readonly Guid FirstId = Guid.NewGuid();

    [Fact]
    public async Task GetAll_ShouldReturnItemsOrderedByName()
    {
        await using var context = await CreateSeededContext();
        var sut = new RoleRepository(context, Substitute.For<ILogger<RoleRepository>>());

        var result = await sut.GetAll(TestContext.Current.CancellationToken);

        result.Select(item => item.Name).ShouldBe(["agent", "staff"]);
    }

    [Fact]
    public async Task GetById_ShouldReturnItem_WhenFound()
    {
        await using var context = await CreateSeededContext();
        var sut = new RoleRepository(context, Substitute.For<ILogger<RoleRepository>>());

        var result = await sut.GetById(FirstId, TestContext.Current.CancellationToken);

        result.ShouldNotBeNull().Name.ShouldBe("staff");
    }

    [Fact]
    public async Task GetById_ShouldReturnNull_WhenNotFound()
    {
        await using var context = await CreateSeededContext();
        var sut = new RoleRepository(context, Substitute.For<ILogger<RoleRepository>>());

        var result = await sut.GetById(Guid.NewGuid(), TestContext.Current.CancellationToken);

        result.ShouldBeNull();
    }

    private static async Task<ReadOnlyPostgresDbContext> CreateSeededContext()
    {
        var databaseName = Guid.NewGuid().ToString();

        await using (var writeContext = new PostgresDbContext(
            new DbContextOptionsBuilder<PostgresDbContext>().UseInMemoryDatabase(databaseName).Options))
        {
            await writeContext.Roles.AddRangeAsync(
                new Roles { Id = FirstId, Name = "staff" },
                new Roles { Id = Guid.NewGuid(), Name = "agent" });
            await writeContext.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        return new ReadOnlyPostgresDbContext(
            new DbContextOptionsBuilder<ReadOnlyPostgresDbContext>().UseInMemoryDatabase(databaseName).Options);
    }
}
