// <copyright file="StatusScopeTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Services.Tests.Models;

using Defra.Livestock.Infra.FeatureFlag.Database.Entities;
using Defra.Livestock.Infra.FeatureFlag.Services.Models;

public class StatusScopeTests
{
    [Fact]
    public void InPrecedenceOrder_ShouldPutEnvironmentBeforeRole()
    {
        StatusScope.InPrecedenceOrder("Prod", "admin").ShouldBe(
        [
            new StatusScope("Prod", "admin"),
            new StatusScope("Prod", null),
            new StatusScope(null, "admin"),
            new StatusScope(null, null),
        ]);
    }

    [Fact]
    public void InPrecedenceOrder_ShouldOnlyIncludeAllRolesScopes_WhenNoRoleIsRequested()
    {
        StatusScope.InPrecedenceOrder("Prod", null).ShouldBe(
        [
            new StatusScope("Prod", null),
            new StatusScope(null, null),
        ]);
    }

    [Theory]
    [InlineData("Prod", "admin", "Prod", "admin", true)]
    [InlineData("Prod", null, "Prod", null, true)]
    [InlineData(null, null, null, null, true)]
    [InlineData("Prod", null, "Prod", "admin", false)]
    [InlineData(null, "admin", "Prod", "admin", false)]
    [InlineData("Prod", "admin", "Dev", "admin", false)]
    [InlineData("Prod", "admin", "Prod", "viewer", false)]
    public void Matches_ShouldRequireExactEnvironmentAndRole_TreatingNullAsAll(
        string? scopeEnvironment,
        string? scopeRole,
        string? statusEnvironment,
        string? statusRole,
        bool expected)
    {
        var status = new FeatureFlagStatuses
        {
            Environment = statusEnvironment is null ? null : new Environments { Name = statusEnvironment },
            Role = statusRole is null ? null : new Roles { Name = statusRole },
            UpdatedBy = "tester",
        };

        new StatusScope(scopeEnvironment, scopeRole).Matches(status).ShouldBe(expected);
    }
}
