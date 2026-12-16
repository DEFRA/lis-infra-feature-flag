// <copyright file="RoleRepository.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Repositories.Roles;

using Defra.Livestock.Infra.FeatureFlag.Database;
using Defra.Livestock.Infra.FeatureFlag.Database.Entities;
using Microsoft.Extensions.Logging;

public partial class RoleRepository(
    ReadOnlyPostgresDbContext readOnlyContext,
    ILogger<RoleRepository> logger)
    : IRoleRepository
{
    public async Task<List<Roles>> GetAll(CancellationToken cancellationToken = default)
    {
        LogGettingListOfRoles();

        var result = await readOnlyContext.Roles
            .AsNoTracking()
            .OrderBy(role => role.Name)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task<Roles?> GetById(Guid roleId, CancellationToken cancellationToken = default)
    {
        LogGettingRoleById(roleId);

        return await readOnlyContext.Roles
            .AsNoTracking()
            .SingleOrDefaultAsync(role => role.Id == roleId, cancellationToken);
    }
}
