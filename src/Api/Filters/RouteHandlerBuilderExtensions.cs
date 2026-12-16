// <copyright file="RouteHandlerBuilderExtensions.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Api.Filters;

using Defra.Livestock.Infra.FeatureFlag.Api.MetaData;
using Defra.Livestock.Infra.FeatureFlag.Models.Requests.FeatureFlags.Base;

public static class RouteHandlerBuilderExtensions
{
    /// <summary>
    /// Maps the product, environment and role headers onto the request, and marks the endpoint so the API
    /// documentation lists those headers.
    /// </summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="builder">The route handler builder.</param>
    /// <returns>The builder, for chaining.</returns>
    public static RouteHandlerBuilder WithRequestHeaderMapping<T>(this RouteHandlerBuilder builder)
        where T : OperationByProductAndEnvironment =>
        builder
            .AddEndpointFilter<RequestHeaderMappingFilter<T>>()
            .WithMetadata(new MapsRequestHeaders());
}
