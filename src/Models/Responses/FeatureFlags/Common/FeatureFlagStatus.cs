// <copyright file="FeatureFlagStatus.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Models.Responses.FeatureFlags.Common;

public class FeatureFlagStatus()
{
    public required string FlagName { get; set; }

    public bool FlagEnabled { get; init; }
}
