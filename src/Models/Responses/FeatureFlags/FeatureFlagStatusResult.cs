// <copyright file="FeatureFlagStatusResult.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Models.Responses.FeatureFlags;

using Defra.Livestock.Infra.FeatureFlag.Models.Responses.FeatureFlags.Common;

public class FeatureFlagStatusResult : FeatureFlagStatus
{
    public required bool Success { get; init; }
}
