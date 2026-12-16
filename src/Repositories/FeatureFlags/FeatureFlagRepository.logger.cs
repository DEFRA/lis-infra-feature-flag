// <copyright file="FeatureFlagRepository.logger.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Repositories.FeatureFlags;

using Microsoft.Extensions.Logging;

public partial class FeatureFlagRepository
{
    [LoggerMessage(LogLevel.Information, "Getting list of feature flags")]
    partial void LogGettingList();

    [LoggerMessage(LogLevel.Information, "Getting feature flag by id {Id}")]
    partial void LogGettingById(Guid id);
}
