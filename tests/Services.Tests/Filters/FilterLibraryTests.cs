// <copyright file="FilterLibraryTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Services.Tests.Filters;

using Defra.Livestock.Infra.FeatureFlag.Database.Entities;
using Defra.Livestock.Infra.FeatureFlag.Services.Filters;

public class FilterLibraryTests
{
    private static readonly Products Lis = new() { Id = Guid.NewGuid(), Name = "LIS" };
    private static readonly Products Other = new() { Id = Guid.NewGuid(), Name = "Other" };

    [Theory]
    [InlineData("LIS", true)]
    [InlineData("Other", false)]
    [InlineData(null, false)]
    public void ProductSpecificFilter_ShouldMatchOnProductName(string? productName, bool expected)
    {
        var filter = FilterLibrary.Data.ProductSpecificFilter(productName).Compile();

        filter(CreateStatus()).ShouldBe(expected);
    }

    [Fact]
    public void ProductSpecificFilter_ShouldNotMatch_WhenStatusHasNoProduct()
    {
        var filter = FilterLibrary.Data.ProductSpecificFilter("LIS").Compile();

        filter(CreateStatus(withProduct: false)).ShouldBeFalse();
    }

    [Theory]
    [InlineData("Payments", "LIS", true)]
    [InlineData("Other", "LIS", false)]
    [InlineData("Payments", "Other", false)]
    [InlineData(null, "LIS", false)]
    [InlineData("Payments", null, false)]
    public void GroupWithProductSpecificFilter_ShouldMatchOnGroupAndProduct(
        string? groupName,
        string? productName,
        bool expected)
    {
        var filter = FilterLibrary.Data.GroupWithProductSpecificFilter(groupName, productName).Compile();

        filter(CreateStatus()).ShouldBe(expected);
    }

    [Fact]
    public void GroupWithProductSpecificFilter_ShouldNotMatch_WhenGroupBelongsToAnotherProduct()
    {
        var filter = FilterLibrary.Data.GroupWithProductSpecificFilter("Payments", "LIS").Compile();

        filter(CreateStatus(groupProduct: Other)).ShouldBeFalse();
        filter(CreateStatus(withGroupProduct: false)).ShouldBeFalse();
    }

    [Theory]
    [InlineData(null, "NewUi", true)]
    [InlineData("NewUi", "NewUi", true)]
    [InlineData("OldUi", "NewUi", false)]
    [InlineData("NewUi", null, false)]
    public void FlagAgnosticAndSpecificFilter_ShouldMatchGroupRowsAndNamedFlag(
        string? statusFlagName,
        string? flagName,
        bool expected)
    {
        var filter = FilterLibrary.Data.FlagAgnosticAndSpecificFilter(flagName).Compile();

        filter(CreateStatus(flagName: statusFlagName)).ShouldBe(expected);
    }

    [Theory]
    [InlineData(null, null, true)]
    [InlineData(null, "NewUi", false)]
    [InlineData("Prod", null, false)]
    public void EnvironmentAgnosticGroupStatus_ShouldMatchGroupRowWithoutEnvironment(
        string? environmentName,
        string? flagName,
        bool expected)
    {
        var select = FilterLibrary.GroupStatusSelect.EnvironmentAgnosticGroupStatus();

        select(CreateStatus(flagName: flagName, environmentName: environmentName)).ShouldBe(expected);
    }

    [Theory]
    [InlineData("Prod", null, "Prod", true)]
    [InlineData("Dev", null, "Prod", false)]
    [InlineData(null, null, "Prod", false)]
    [InlineData("Prod", "NewUi", "Prod", false)]
    public void EnvironmentSpecificGroupStatus_ShouldMatchGroupRowForEnvironment(
        string? statusEnvironmentName,
        string? flagName,
        string environmentName,
        bool expected)
    {
        var select = FilterLibrary.GroupStatusSelect.EnvironmentSpecificGroupStatus(environmentName);

        select(CreateStatus(flagName: flagName, environmentName: statusEnvironmentName)).ShouldBe(expected);
    }

    [Theory]
    [InlineData("NewUi", true)]
    [InlineData(null, false)]
    public void AllFlags_ShouldMatchFlagRowsOnly(string? flagName, bool expected)
    {
        var select = FilterLibrary.FlagStatusSelect.AllFlags();

        select(CreateStatus(flagName: flagName)).ShouldBe(expected);
    }

    [Theory]
    [InlineData("NewUi", "NewUi", true)]
    [InlineData("OldUi", "NewUi", false)]
    [InlineData(null, "NewUi", false)]
    [InlineData("NewUi", null, false)]
    public void SpecificFlag_ShouldMatchNamedFlagOnly(string? statusFlagName, string? flagName, bool expected)
    {
        var select = FilterLibrary.FlagStatusSelect.SpecificFlag(flagName);

        select(CreateStatus(flagName: statusFlagName)).ShouldBe(expected);
    }

    private static FeatureFlagStatuses CreateStatus(
        string? flagName = null,
        string? environmentName = null,
        Products? groupProduct = null,
        bool withProduct = true,
        bool withGroupProduct = true)
    {
        var product = withProduct ? Lis : null;
        var group = new FeatureGroups
        {
            Id = Guid.NewGuid(),
            Name = "Payments",
            Product = withGroupProduct ? groupProduct ?? Lis : null,
        };

        return new FeatureFlagStatuses
        {
            Group = group,
            Product = product,
            Flag = flagName is null ? null : new FeatureFlags { Name = flagName, Group = group },
            Environment = environmentName is null ? null : new Environments { Name = environmentName },
            UpdatedBy = "tester",
        };
    }
}
