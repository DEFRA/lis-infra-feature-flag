// <copyright file="FeatureGroupRepository.logger.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Repositories.FeatureGroups;

using Microsoft.Extensions.Logging;

public partial class FeatureGroupRepository
{
    [LoggerMessage(LogLevel.Information, "Getting list of feature groups")]
    partial void LogGettingList();

    [LoggerMessage(LogLevel.Information, "Getting feature group by id {Id}")]
    partial void LogGettingById(Guid id);
}
