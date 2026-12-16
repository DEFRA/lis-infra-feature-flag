// <copyright file="FeatureGroupAndFlagStatuses.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Services.Models;

using Defra.Livestock.Infra.FeatureFlag.Database.Entities;
using Defra.Livestock.Infra.FeatureFlag.Database.Extensions;

public class FeatureGroupAndFlagStatuses
{
    /// <summary>
    /// Gets the scopes the request matches, most specific first.
    /// </summary>
    public IReadOnlyList<StatusScope> Scopes { get; init; } = [];

    public List<FeatureFlagStatuses> GroupStatuses { get; init; } = [];

    public List<FeatureFlagStatuses> FeatureFlagStatuses { get; init; } = [];

    /// <summary>
    /// Gets the group row for the most specific scope that has one.
    /// </summary>
    public FeatureFlagStatuses? EffectiveGroupStatus =>
        Scopes.Select(GetGroupStatus).FirstOrDefault(status => status != null);

    public bool IsGroupEnabled => EffectiveGroupStatus.IsFlagActive();

    public bool HasGroupStatus => EffectiveGroupStatus != null;

    public FeatureFlagStatuses? GetGroupStatus(StatusScope scope) =>
        GroupStatuses.SingleOrDefault(scope.Matches);

    /// <summary>
    /// Gets the flag row from the most specific scope whose group row is active and that has a row for the flag.
    /// </summary>
    /// <param name="flagName">The flag name.</param>
    /// <returns>The flag row, or null when no active scope sets the flag.</returns>
    public FeatureFlagStatuses? GetEffectiveFlagStatus(string flagName) =>
        Scopes
            .Where(scope => GetGroupStatus(scope).IsFlagActive())
            .Select(scope => FeatureFlagStatuses.SingleOrDefault(status =>
                status.Flag?.Name == flagName && scope.Matches(status)))
            .FirstOrDefault(status => status != null);

    public List<string> GetUniqueFeatureFlagNames() =>
        FeatureFlagStatuses
            .Select(status => status.Flag?.Name)
            .OfType<string>()
            .Distinct()
            .ToList();

    public bool GetHasFlagWithName(string flagName) =>
        FeatureFlagStatuses.Any(status => status.Flag?.Name == flagName);
}
