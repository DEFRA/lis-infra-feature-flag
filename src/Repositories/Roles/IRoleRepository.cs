// <copyright file="IRoleRepository.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Repositories.Roles;

using Defra.Livestock.Infra.FeatureFlag.Database.Entities;

public interface IRoleRepository
{
    Task<List<Roles>> GetAll(CancellationToken cancellationToken = default);

    Task<Roles?> GetById(Guid roleId, CancellationToken cancellationToken = default);
}
