// <copyright file="ProductRepository.logger.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Repositories.Products;

using Microsoft.Extensions.Logging;

public partial class ProductRepository
{
    [LoggerMessage(LogLevel.Information, "Getting list of products")]
    partial void LogGettingListOfProducts();

    [LoggerMessage(LogLevel.Information, "Getting product by id {ProductId}")]
    partial void LogGettingProductById(Guid productId);
}
