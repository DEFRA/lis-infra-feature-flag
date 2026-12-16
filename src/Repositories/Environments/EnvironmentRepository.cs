// <copyright file="EnvironmentRepository.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Repositories.Environments;

using Defra.Livestock.Infra.FeatureFlag.Database;
using Defra.Livestock.Infra.FeatureFlag.Database.Entities;
using Microsoft.Extensions.Logging;

public partial class EnvironmentRepository(
    ReadOnlyPostgresDbContext readOnlyContext,
    ILogger<EnvironmentRepository> logger)
    : IEnvironmentRepository
{
    public async Task<List<Environments>> GetAll(CancellationToken cancellationToken = default)
    {
        LogGettingList();

        return await readOnlyContext.Environments
            .AsNoTracking()
            .OrderBy(environment => environment.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Environments?> GetById(Guid environmentId, CancellationToken cancellationToken = default)
    {
        LogGettingById(environmentId);

        return await readOnlyContext.Environments
            .AsNoTracking()
            .SingleOrDefaultAsync(environment => environment.Id == environmentId, cancellationToken);
    }
}
