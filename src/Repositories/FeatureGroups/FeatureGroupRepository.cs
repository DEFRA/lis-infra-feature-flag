// <copyright file="FeatureGroupRepository.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Repositories.FeatureGroups;

using Defra.Livestock.Infra.FeatureFlag.Database;
using Defra.Livestock.Infra.FeatureFlag.Database.Entities;
using Microsoft.Extensions.Logging;

public partial class FeatureGroupRepository(
    ReadOnlyPostgresDbContext readOnlyContext,
    ILogger<FeatureGroupRepository> logger)
    : IFeatureGroupRepository
{
    public async Task<List<FeatureGroups>> GetAll(CancellationToken cancellationToken = default)
    {
        LogGettingList();

        return await readOnlyContext.FeatureGroups
            .AsNoTracking()
            .OrderBy(group => group.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<FeatureGroups?> GetById(Guid groupId, CancellationToken cancellationToken = default)
    {
        LogGettingById(groupId);

        return await readOnlyContext.FeatureGroups
            .AsNoTracking()
            .SingleOrDefaultAsync(group => group.Id == groupId, cancellationToken);
    }
}
