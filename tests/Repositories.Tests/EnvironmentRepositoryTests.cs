// <copyright file="EnvironmentRepositoryTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Repositories.Tests;

using Defra.Livestock.Infra.FeatureFlag.Database;
using Defra.Livestock.Infra.FeatureFlag.Database.Entities;
using Defra.Livestock.Infra.FeatureFlag.Repositories.Environments;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NSubstitute;

public class EnvironmentRepositoryTests
{
    private static readonly Guid FirstId = Guid.NewGuid();

    [Fact]
    public async Task GetAll_ShouldReturnItemsOrderedByName()
    {
        await using var context = await CreateSeededContext();
        var sut = new EnvironmentRepository(context, Substitute.For<ILogger<EnvironmentRepository>>());

        var result = await sut.GetAll(TestContext.Current.CancellationToken);

        result.Select(item => item.Name).ShouldBe(["dev", "prod"]);
    }

    [Fact]
    public async Task GetById_ShouldReturnItem_WhenFound()
    {
        await using var context = await CreateSeededContext();
        var sut = new EnvironmentRepository(context, Substitute.For<ILogger<EnvironmentRepository>>());

        var result = await sut.GetById(FirstId, TestContext.Current.CancellationToken);

        result.ShouldNotBeNull().Name.ShouldBe("prod");
    }

    [Fact]
    public async Task GetById_ShouldReturnNull_WhenNotFound()
    {
        await using var context = await CreateSeededContext();
        var sut = new EnvironmentRepository(context, Substitute.For<ILogger<EnvironmentRepository>>());

        var result = await sut.GetById(Guid.NewGuid(), TestContext.Current.CancellationToken);

        result.ShouldBeNull();
    }

    private static async Task<ReadOnlyPostgresDbContext> CreateSeededContext()
    {
        var databaseName = Guid.NewGuid().ToString();

        await using (var writeContext = new PostgresDbContext(
            new DbContextOptionsBuilder<PostgresDbContext>().UseInMemoryDatabase(databaseName).Options))
        {
            await writeContext.Environments.AddRangeAsync(
                new Environments { Id = FirstId, Name = "prod" },
                new Environments { Id = Guid.NewGuid(), Name = "dev" });
            await writeContext.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        return new ReadOnlyPostgresDbContext(
            new DbContextOptionsBuilder<ReadOnlyPostgresDbContext>().UseInMemoryDatabase(databaseName).Options);
    }
}
