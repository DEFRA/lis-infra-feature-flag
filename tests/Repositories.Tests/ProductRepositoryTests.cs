// <copyright file="ProductRepositoryTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Repositories.Tests;

using Defra.Livestock.Infra.FeatureFlag.Database;
using Defra.Livestock.Infra.FeatureFlag.Database.Entities;
using Defra.Livestock.Infra.FeatureFlag.Repositories.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NSubstitute;

public class ProductRepositoryTests
{
    private static readonly Guid LisId = Guid.NewGuid();
    private static readonly Guid AlphaId = Guid.NewGuid();

    [Fact]
    public async Task GetAll_ShouldReturnProductsOrderedByName()
    {
        await using var context = await CreateSeededContext();
        var sut = new ProductRepository(context, Substitute.For<ILogger<ProductRepository>>());

        var result = await sut.GetAll(TestContext.Current.CancellationToken);

        result.Select(product => product.Name).ShouldBe(["Alpha", "LIS"]);
    }

    [Fact]
    public async Task GetById_ShouldReturnProduct_WhenFound()
    {
        await using var context = await CreateSeededContext();
        var sut = new ProductRepository(context, Substitute.For<ILogger<ProductRepository>>());

        var result = await sut.GetById(LisId, TestContext.Current.CancellationToken);

        result.ShouldNotBeNull();
        result.Name.ShouldBe("LIS");
    }

    [Fact]
    public async Task GetById_ShouldReturnNull_WhenNotFound()
    {
        await using var context = await CreateSeededContext();
        var sut = new ProductRepository(context, Substitute.For<ILogger<ProductRepository>>());

        var result = await sut.GetById(Guid.NewGuid(), TestContext.Current.CancellationToken);

        result.ShouldBeNull();
    }

    private static async Task<ReadOnlyPostgresDbContext> CreateSeededContext()
    {
        var databaseName = Guid.NewGuid().ToString();

        await using (var writeContext = new PostgresDbContext(
            new DbContextOptionsBuilder<PostgresDbContext>().UseInMemoryDatabase(databaseName).Options))
        {
            await writeContext.Products.AddRangeAsync(
                new Products { Id = LisId, Name = "LIS" },
                new Products { Id = AlphaId, Name = "Alpha" });
            await writeContext.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        return new ReadOnlyPostgresDbContext(
            new DbContextOptionsBuilder<ReadOnlyPostgresDbContext>().UseInMemoryDatabase(databaseName).Options);
    }
}
