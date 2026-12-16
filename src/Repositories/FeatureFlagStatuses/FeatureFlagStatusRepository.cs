// <copyright file="FeatureFlagStatusRepository.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Repositories.FeatureFlagStatuses;

using System.Linq.Expressions;
using Defra.Livestock.Infra.FeatureFlag.Database;
using Defra.Livestock.Infra.FeatureFlag.Database.Entities;
using Microsoft.Extensions.Logging;

public partial class FeatureFlagStatusRepository(
    ReadOnlyPostgresDbContext readOnlyContext,
    ILogger<FeatureFlagStatusRepository> logger)
    : IFeatureFlagStatusRepository
{
    public async Task<List<FeatureFlagStatuses>> GetList(
        Expression<Func<FeatureFlagStatuses, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        LogGettingListOfFeatureFlagStatuses();

        var result = await readOnlyContext.FeatureFlagStatuses
            .AsSplitQuery()
            .Where(predicate)
            .Include(p => p.Environment)
            .Include(p => p.Flag)
            .Include(p => p.Group)
            .Include(p => p.Role)
            .ToListAsync(cancellationToken);

        return result;
    }
}
