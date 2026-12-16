// <copyright file="EnvironmentRepository.logger.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Repositories.Environments;

using Microsoft.Extensions.Logging;

public partial class EnvironmentRepository
{
    [LoggerMessage(LogLevel.Information, "Getting list of environments")]
    partial void LogGettingList();

    [LoggerMessage(LogLevel.Information, "Getting environment by id {Id}")]
    partial void LogGettingById(Guid id);
}
