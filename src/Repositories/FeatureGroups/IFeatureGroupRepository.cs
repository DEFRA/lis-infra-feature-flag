// <copyright file="IFeatureGroupRepository.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Repositories.FeatureGroups;

using Defra.Livestock.Infra.FeatureFlag.Database.Entities;

public interface IFeatureGroupRepository
{
    Task<List<FeatureGroups>> GetAll(CancellationToken cancellationToken = default);

    Task<FeatureGroups?> GetById(Guid groupId, CancellationToken cancellationToken = default);
}
