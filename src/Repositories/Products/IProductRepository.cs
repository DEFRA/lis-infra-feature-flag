// <copyright file="IProductRepository.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Repositories.Products;

using Defra.Livestock.Infra.FeatureFlag.Database.Entities;

public interface IProductRepository
{
    Task<List<Products>> GetAll(CancellationToken cancellationToken = default);

    Task<Products?> GetById(Guid productId, CancellationToken cancellationToken = default);
}
