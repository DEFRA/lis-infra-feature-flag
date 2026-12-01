// <copyright file="HealthEndpointsTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Api.Tests.Endpoints.Health;

using Defra.Livestock.Infra.FeatureFlag.Api.Endpoints.Health;
using Defra.Livestock.Infra.FeatureFlag.Api.MetaData;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Health;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Routing;

public class HealthEndpointsTests
{
    [Fact]
    public void UseHealthEndpoints_ShouldMapAnonymousHealthRoute()
    {
        var app = WebApplication.CreateBuilder().Build();

        app.UseHealthEndpoints();

        var endpoint = ((IEndpointRouteBuilder)app).DataSources
            .SelectMany(dataSource => dataSource.Endpoints)
            .OfType<RouteEndpoint>()
            .ShouldHaveSingleItem();

        endpoint.RoutePattern.RawText.ShouldBe(RouteNames.Health);
        endpoint.Metadata.GetMetadata<IEndpointNameMetadata>()?.EndpointName.ShouldBe(OpenApiMetadata.Get.Name);
        endpoint.Metadata.GetMetadata<IEndpointSummaryMetadata>()?.Summary.ShouldBe(OpenApiMetadata.Get.Summary);
        endpoint.Metadata.GetMetadata<IEndpointDescriptionMetadata>()?.Description
            .ShouldBe(OpenApiMetadata.Get.Description);
        endpoint.Metadata.GetMetadata<ITagsMetadata>()!.Tags.ShouldContain(OpenApiMetadata.Tag);
        endpoint.Metadata.GetMetadata<IgnoreApiKeyCheck>().ShouldNotBeNull();
        endpoint.Metadata.GetMetadata<IgnoreCorrelationIdCheck>().ShouldNotBeNull();
    }

    [Fact]
    public async Task Get_ReturnsOk()
    {
        // Act
        var result = await (Task<IResult>)typeof(HealthEndpoints)
            .GetMethod(
                "CalculateHealthRoute",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!
            .Invoke(null, [])!;

        // Assert
        result.ShouldBeOfType<Ok<HealthStatus>>();

        ((Ok<HealthStatus>)result).Value!.Status.ShouldBe("ok");
    }
}
