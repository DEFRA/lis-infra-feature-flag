// <copyright file="FeatureFlagRepository.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Repositories.FeatureFlags;

using Defra.Livestock.Infra.FeatureFlag.Database;
using Defra.Livestock.Infra.FeatureFlag.Database.Entities;
using Microsoft.Extensions.Logging;

public partial class FeatureFlagRepository(
    ReadOnlyPostgresDbContext readOnlyContext,
    ILogger<FeatureFlagRepository> logger)
    : IFeatureFlagRepository
{
    public async Task<List<FeatureFlags>> GetAll(CancellationToken cancellationToken = default)
    {
        LogGettingList();

        return await readOnlyContext.FeatureFlags
            .AsNoTracking()
            .OrderBy(flag => flag.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<FeatureFlags?> GetById(Guid flagId, CancellationToken cancellationToken = default)
    {
        LogGettingById(flagId);

        return await readOnlyContext.FeatureFlags
            .AsNoTracking()
            .SingleOrDefaultAsync(flag => flag.Id == flagId, cancellationToken);
    }
}
