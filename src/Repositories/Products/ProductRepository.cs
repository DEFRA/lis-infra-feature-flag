// <copyright file="ProductRepository.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Repositories.Products;

using Defra.Livestock.Infra.FeatureFlag.Database;
using Defra.Livestock.Infra.FeatureFlag.Database.Entities;
using Microsoft.Extensions.Logging;

public partial class ProductRepository(
    ReadOnlyPostgresDbContext readOnlyContext,
    ILogger<ProductRepository> logger)
    : IProductRepository
{
    public async Task<List<Products>> GetAll(CancellationToken cancellationToken = default)
    {
        LogGettingListOfProducts();

        var result = await readOnlyContext.Products
            .AsNoTracking()
            .OrderBy(product => product.Name)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task<Products?> GetById(Guid productId, CancellationToken cancellationToken = default)
    {
        LogGettingProductById(productId);

        var result = await readOnlyContext.Products
            .AsNoTracking()
            .SingleOrDefaultAsync(product => product.Id == productId, cancellationToken);

        return result;
    }
}
