// <copyright file="HealthEndpoints.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Api.Endpoints.Health;

using Defra.Livestock.Infra.FeatureFlag.Api.MetaData;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Health;

public static class HealthEndpoints
{
    public static void UseHealthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(RouteNames.Health, CalculateHealthRoute)
            .WithName(OpenApiMetadata.Get.Name)
            .WithTags(OpenApiMetadata.Tag)
            .WithSummary(OpenApiMetadata.Get.Summary)
            .WithDescription(OpenApiMetadata.Get.Description)
            .WithMetadata(new IgnoreCorrelationIdCheck())
            .WithMetadata(new IgnoreApiKeyCheck());
    }

    private static Task<IResult> CalculateHealthRoute()
    {
        return Task.FromResult(Results.Ok(new HealthStatus() { Status = "ok" }));
    }
}
