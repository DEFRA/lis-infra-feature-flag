// <copyright file="FeatureGroupAndFlagStatusesTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Services.Tests.Models;

using Defra.Livestock.Infra.FeatureFlag.Database.Domain;
using Defra.Livestock.Infra.FeatureFlag.Database.Entities;
using Defra.Livestock.Infra.FeatureFlag.Services.Models;

public class FeatureGroupAndFlagStatusesTests
{
    [Theory]
    [InlineData("Prod", "admin")]
    [InlineData("Prod", null)]
    [InlineData(null, "admin")]
    [InlineData(null, null)]
    public void EffectiveGroupStatus_ShouldUseMostSpecificScopeWithAGroupRow(
        string? expectedEnvironment,
        string? expectedRole)
    {
        List<FeatureFlagStatuses> groupStatuses =
        [
            CreateStatus(environmentName: "Prod", roleName: "admin"),
            CreateStatus(environmentName: "Prod"),
            CreateStatus(roleName: "admin"),
            CreateStatus(),
        ];
        var expected = groupStatuses.Single(new StatusScope(expectedEnvironment, expectedRole).Matches);

        // Remove every row more specific than the expected one.
        var moreSpecific = StatusScope.InPrecedenceOrder("Prod", "admin")
            .TakeWhile(scope => scope != new StatusScope(expectedEnvironment, expectedRole));
        groupStatuses.RemoveAll(status => moreSpecific.Any(scope => scope.Matches(status)));

        var sut = new FeatureGroupAndFlagStatuses
        {
            Scopes = StatusScope.InPrecedenceOrder("Prod", "admin"),
            GroupStatuses = groupStatuses,
        };

        sut.EffectiveGroupStatus.ShouldBeSameAs(expected);
    }

    [Fact]
    public void IsGroupEnabled_ShouldFollowMostSpecificGroupRow_EvenWhenLessSpecificRowsAreEnabled()
    {
        var sut = new FeatureGroupAndFlagStatuses
        {
            Scopes = StatusScope.InPrecedenceOrder("Prod", "admin"),
            GroupStatuses = [CreateStatus(roleName: "admin", manualEnabled: false), CreateStatus(manualEnabled: true)],
        };

        sut.IsGroupEnabled.ShouldBeFalse();
        sut.HasGroupStatus.ShouldBeTrue();
    }

    [Fact]
    public void EffectiveGroupStatus_ShouldIgnoreRowsForOtherEnvironmentsAndRoles()
    {
        var sut = new FeatureGroupAndFlagStatuses
        {
            Scopes = StatusScope.InPrecedenceOrder("Prod", "admin"),
            GroupStatuses = [CreateStatus(environmentName: "Dev"), CreateStatus(roleName: "viewer")],
        };

        sut.EffectiveGroupStatus.ShouldBeNull();
        sut.IsGroupEnabled.ShouldBeFalse();
        sut.HasGroupStatus.ShouldBeFalse();
    }

    [Fact]
    public void EffectiveGroupStatus_ShouldOnlyUseAllRolesRows_WhenNoRoleIsRequested()
    {
        var allRoles = CreateStatus(environmentName: "Prod");
        var sut = new FeatureGroupAndFlagStatuses
        {
            Scopes = StatusScope.InPrecedenceOrder("Prod", null),
            GroupStatuses = [CreateStatus(environmentName: "Prod", roleName: "admin"), allRoles],
        };

        sut.EffectiveGroupStatus.ShouldBeSameAs(allRoles);
    }

    [Fact]
    public void GetEffectiveFlagStatus_ShouldUseMostSpecificActiveScopeThatSetsTheFlag()
    {
        var environmentFlag = CreateStatus(flagName: "NewUi", environmentName: "Prod");
        var sut = new FeatureGroupAndFlagStatuses
        {
            Scopes = StatusScope.InPrecedenceOrder("Prod", "admin"),
            GroupStatuses = [CreateStatus(environmentName: "Prod", roleName: "admin"), CreateStatus(environmentName: "Prod")],
            FeatureFlagStatuses = [environmentFlag, CreateStatus(flagName: "NewUi")],
        };

        sut.GetEffectiveFlagStatus("NewUi").ShouldBeSameAs(environmentFlag);
    }

    [Fact]
    public void GetEffectiveFlagStatus_ShouldSkipScopes_WhoseGroupRowIsNotActive()
    {
        var allRolesFlag = CreateStatus(flagName: "NewUi", environmentName: "Prod");
        var sut = new FeatureGroupAndFlagStatuses
        {
            Scopes = StatusScope.InPrecedenceOrder("Prod", "admin"),
            GroupStatuses =
            [
                CreateStatus(environmentName: "Prod", roleName: "admin", manualEnabled: false),
                CreateStatus(environmentName: "Prod"),
            ],
            FeatureFlagStatuses = [CreateStatus(flagName: "NewUi", environmentName: "Prod", roleName: "admin"), allRolesFlag],
        };

        sut.GetEffectiveFlagStatus("NewUi").ShouldBeSameAs(allRolesFlag);
    }

    [Fact]
    public void GetEffectiveFlagStatus_ShouldReturnNull_WhenFlagIsOnlySetForAnotherRole()
    {
        var sut = new FeatureGroupAndFlagStatuses
        {
            Scopes = StatusScope.InPrecedenceOrder("Prod", "admin"),
            GroupStatuses = [CreateStatus()],
            FeatureFlagStatuses = [CreateStatus(flagName: "NewUi", roleName: "viewer")],
        };

        sut.GetEffectiveFlagStatus("NewUi").ShouldBeNull();
        sut.GetHasFlagWithName("NewUi").ShouldBeTrue();
    }

    [Fact]
    public void GetUniqueFeatureFlagNames_ShouldReturnEachFlagNameOnce()
    {
        var sut = new FeatureGroupAndFlagStatuses
        {
            FeatureFlagStatuses =
            [
                CreateStatus(flagName: "NewUi"),
                CreateStatus(flagName: "NewUi", roleName: "admin"),
                CreateStatus(flagName: "OldUi"),
            ],
        };

        sut.GetUniqueFeatureFlagNames().ShouldBe(["NewUi", "OldUi"]);
    }

    private static FeatureFlagStatuses CreateStatus(
        string? flagName = null,
        string? environmentName = null,
        string? roleName = null,
        bool manualEnabled = true)
    {
        var group = new FeatureGroups { Name = "Payments" };

        return new FeatureFlagStatuses
        {
            ActivationType = ActivationType.Manual,
            ManualEnabled = manualEnabled,
            Group = group,
            Flag = flagName is null ? null : new FeatureFlags { Name = flagName, Group = group },
            Environment = environmentName is null ? null : new Environments { Name = environmentName },
            Role = roleName is null ? null : new Roles { Name = roleName },
            UpdatedBy = "tester",
        };
    }
}
