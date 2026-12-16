// <copyright file="IFeatureFlagRepository.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Repositories.FeatureFlags;

using Defra.Livestock.Infra.FeatureFlag.Database.Entities;

public interface IFeatureFlagRepository
{
    Task<List<FeatureFlags>> GetAll(CancellationToken cancellationToken = default);

    Task<FeatureFlags?> GetById(Guid flagId, CancellationToken cancellationToken = default);
}
