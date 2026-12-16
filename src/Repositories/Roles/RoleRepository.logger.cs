// <copyright file="RoleRepository.logger.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Repositories.Roles;

using Microsoft.Extensions.Logging;

public partial class RoleRepository
{
    [LoggerMessage(LogLevel.Information, "Getting list of roles")]
    partial void LogGettingListOfRoles();

    [LoggerMessage(LogLevel.Information, "Getting role by id {RoleId}")]
    partial void LogGettingRoleById(Guid roleId);
}
