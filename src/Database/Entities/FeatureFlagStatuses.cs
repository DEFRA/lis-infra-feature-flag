// <copyright file="FeatureFlagStatuses.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Database.Entities;

using Defra.Livestock.Infra.FeatureFlag.Database.Domain;

public class FeatureFlagStatuses
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public Guid GroupId { get; set; }

    public Guid? FlagId { get; set; }

    public Guid? EnvironmentId { get; set; }

    public Guid? RoleId { get; set; }

    public ActivationType ActivationType { get; set; }

    public bool? ManualEnabled { get; set; }

    public DateTime? ActivateAfter { get; set; }

    public DateTime? ExpireAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public string UpdatedBy { get; set; } = null!;

    public Products? Product { get; set; }

    public FeatureGroups Group { get; set; } = null!;

    public FeatureFlags? Flag { get; set; }

    public Environments? Environment { get; set; }

    public Roles? Role { get; set; }
}
