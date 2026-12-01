// <copyright file="GetFeatureFlagGroupStatus.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Models.Requests.FeatureFlags;

using Defra.Livestock.Infra.FeatureFlag.Models.Requests.FeatureFlags.Base;

public class GetFeatureFlagGroupStatus : OperationByProductAndEnvironment
{
    public required string GroupName { get; set; }
}
