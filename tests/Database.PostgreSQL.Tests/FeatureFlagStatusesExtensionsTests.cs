// <copyright file="FeatureFlagStatusesExtensionsTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Database.PostgreSQL.Tests;

using Defra.Livestock.Infra.FeatureFlag.Database.Domain;
using Defra.Livestock.Infra.FeatureFlag.Database.Entities;
using Defra.Livestock.Infra.FeatureFlag.Database.Extensions;

public class FeatureFlagStatusesExtensionsTests
{
    [Fact]
    public void IsFlagActive_ShouldReturnFalse_WhenActivationTypeIsUnknown()
    {
        var status = new FeatureFlagStatuses
        {
            ActivationType = (ActivationType)999,
            ManualEnabled = true,
            UpdatedBy = "tester",
            Group = new FeatureGroups(),
        };

        status.IsFlagActive().ShouldBeFalse();
    }

    [Fact]
    public void IsFlagActive_ShouldReturnFalse_WhenStatusIsNull()
    {
        FeatureFlagStatuses? status = null;

        status.IsFlagActive().ShouldBeFalse();
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, false)]
    [InlineData(null, false)]
    public void IsFlagActive_ShouldReturnExpectedValue_ForManualFlags(bool? manualEnabled, bool expected)
    {
        var status = new FeatureFlagStatuses
        {
            ActivationType = ActivationType.Manual,
            ManualEnabled = manualEnabled,
            UpdatedBy = "tester",
            Group = new FeatureGroups(),
        };

        status.IsFlagActive().ShouldBe(expected);
    }

    [Fact]
    public void IsFlagActive_ShouldReturnTrue_WhenScheduledWindowIsActive()
    {
        var status = new FeatureFlagStatuses
        {
            ActivationType = ActivationType.Scheduled,
            ActivateAfter = DateTime.UtcNow.AddMinutes(-5),
            ExpireAt = DateTime.UtcNow.AddMinutes(5),
            UpdatedBy = "tester",
            Group = new FeatureGroups(),
        };

        status.IsFlagActive().ShouldBeTrue();
    }

    [Fact]
    public void IsFlagActive_ShouldReturnFalse_WhenScheduledWindowHasExpired()
    {
        var status = new FeatureFlagStatuses
        {
            ActivationType = ActivationType.Scheduled,
            ActivateAfter = DateTime.UtcNow.AddMinutes(-10),
            ExpireAt = DateTime.UtcNow.AddMinutes(-1),
            UpdatedBy = "tester",
            Group = new FeatureGroups(),
        };

        status.IsFlagActive().ShouldBeFalse();
    }

    [Theory]
    [InlineData(5, false)]
    [InlineData(-5, true)]
    public void IsFlagActive_ShouldRespectActivationTime_WhenScheduledWithoutExpiry(
        int activateAfterMinutes,
        bool expected)
    {
        var status = new FeatureFlagStatuses
        {
            ActivationType = ActivationType.Scheduled,
            ActivateAfter = DateTime.UtcNow.AddMinutes(activateAfterMinutes),
            UpdatedBy = "tester",
            Group = new FeatureGroups(),
        };

        status.IsFlagActive().ShouldBe(expected);
    }
}
