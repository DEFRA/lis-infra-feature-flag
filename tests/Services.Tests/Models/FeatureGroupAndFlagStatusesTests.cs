// <copyright file="FeatureGroupAndFlagStatusesTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Services.Tests.Models;

using Defra.Livestock.Infra.FeatureFlag.Database.Domain;
using Defra.Livestock.Infra.FeatureFlag.Database.Entities;
using Defra.Livestock.Infra.FeatureFlag.Services.Models;

public class FeatureGroupAndFlagStatusesTests
{
    [Fact]
    public void IsGroupEnabled_ShouldPreferEnvironmentSpecificGroupStatus()
    {
        var sut = new FeatureGroupAndFlagStatuses
        {
            EnvironmentSpecificGroupStatus = CreateStatus(manualEnabled: false),
            EnvironmentAgnosticGroupStatus = CreateStatus(manualEnabled: true),
        };

        sut.IsGroupEnabled.ShouldBeFalse();
        sut.HasGroupStatus.ShouldBeTrue();
    }

    [Fact]
    public void IsGroupEnabled_ShouldUseEnvironmentAgnosticGroupStatus_WhenNoEnvironmentSpecificStatus()
    {
        var sut = new FeatureGroupAndFlagStatuses { EnvironmentAgnosticGroupStatus = CreateStatus(manualEnabled: true) };

        sut.IsGroupEnabled.ShouldBeTrue();
        sut.HasGroupStatus.ShouldBeTrue();
    }

    [Fact]
    public void IsGroupEnabled_ShouldBeFalse_WhenThereIsNoGroupStatus()
    {
        var sut = new FeatureGroupAndFlagStatuses();

        sut.IsGroupEnabled.ShouldBeFalse();
        sut.HasGroupStatus.ShouldBeFalse();
        sut.FeatureFlagStatuses.ShouldBeEmpty();
    }

    [Fact]
    public void GetUniqueFeatureFlagNames_ShouldReturnEachFlagNameOnce()
    {
        var sut = new FeatureGroupAndFlagStatuses
        {
            FeatureFlagStatuses =
            [
                CreateStatus(flagName: "NewUi"),
                CreateStatus(flagName: "NewUi"),
                CreateStatus(flagName: "OldUi"),
            ],
        };

        sut.GetUniqueFeatureFlagNames().ShouldBe(["NewUi", "OldUi"]);
    }

    [Theory]
    [InlineData("NewUi", true)]
    [InlineData("Missing", false)]
    public void GetHasFlagWithName_ShouldMatchOnFlagName(string flagName, bool expected)
    {
        var sut = new FeatureGroupAndFlagStatuses
        {
            FeatureFlagStatuses = [CreateStatus(flagName: "NewUi"), CreateStatus()],
        };

        sut.GetHasFlagWithName(flagName).ShouldBe(expected);
    }

    private static FeatureFlagStatuses CreateStatus(string? flagName = null, bool manualEnabled = true)
    {
        var group = new FeatureGroups { Name = "Payments" };

        return new FeatureFlagStatuses
        {
            ActivationType = ActivationType.Manual,
            ManualEnabled = manualEnabled,
            Group = group,
            Flag = flagName is null ? null : new FeatureFlags { Name = flagName, Group = group },
            UpdatedBy = "tester",
        };
    }
}
