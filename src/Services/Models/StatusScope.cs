// <copyright file="StatusScope.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Services.Models;

using Defra.Livestock.Infra.FeatureFlag.Database.Entities;

/// <summary>
/// The environment and role a status row applies to. A null name means the row applies to all of them.
/// </summary>
public sealed record StatusScope(string? EnvironmentName, string? RoleName)
{
    /// <summary>
    /// Gets the scopes a request can match, most specific first. Environment takes precedence over role.
    /// </summary>
    public static IReadOnlyList<StatusScope> InPrecedenceOrder(string? environmentName, string? roleName) =>
    [
        .. new[]
        {
            new StatusScope(environmentName, roleName),
            new StatusScope(environmentName, null),
            new StatusScope(null, roleName),
            new StatusScope(null, null),
        }.Distinct(),
    ];

    public bool Matches(FeatureFlagStatuses status) =>
        (EnvironmentName is null ? status.Environment is null : status.Environment?.Name == EnvironmentName) &&
        (RoleName is null ? status.Role is null : status.Role?.Name == RoleName);
}
