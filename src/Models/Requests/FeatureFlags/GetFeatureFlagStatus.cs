// <copyright file="GetFeatureFlagStatus.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Models.Requests.FeatureFlags;

using Defra.Livestock.Infra.FeatureFlag.Models.Requests.FeatureFlags.Base;

public class GetFeatureFlagStatus : OperationByProductAndEnvironment
{
    public required string GroupName { get; set; }

    public required string FlagName { get; set; }
}
