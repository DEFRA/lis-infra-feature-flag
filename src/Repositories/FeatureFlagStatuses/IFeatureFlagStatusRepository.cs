// <copyright file="IFeatureFlagStatusRepository.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Repositories.FeatureFlagStatuses;

using Defra.Livestock.Infra.FeatureFlag.Database.Entities;
using Defra.Livestock.Sdk.Api.Strategies.Abstractions.Repositories;

public interface IFeatureFlagStatusRepository : IRepoListable<FeatureFlagStatuses>;
