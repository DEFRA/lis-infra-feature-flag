// <copyright file="IEnvironmentRepository.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Repositories.Environments;

using Defra.Livestock.Infra.FeatureFlag.Database.Entities;

public interface IEnvironmentRepository
{
    Task<List<Environments>> GetAll(CancellationToken cancellationToken = default);

    Task<Environments?> GetById(Guid environmentId, CancellationToken cancellationToken = default);
}
