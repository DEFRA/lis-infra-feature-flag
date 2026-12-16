// <copyright file="PublicEndpointsTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Api.Tests.Endpoints.FeatureFlags;

using System.Reflection;
using Defra.Livestock.Infra.FeatureFlag.Api.Endpoints.Health;
using Defra.Livestock.Infra.FeatureFlag.Api.Endpoints.Public;
using Defra.Livestock.Infra.FeatureFlag.Api.Endpoints.Resources;
using Defra.Livestock.Infra.FeatureFlag.Models.Requests.FeatureFlags;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.FeatureFlags;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.FeatureFlags.Common;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Root;
using Defra.Livestock.Infra.FeatureFlag.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Routing;
using NSubstitute;
using PublicOpenApiMetadata = Defra.Livestock.Infra.FeatureFlag.Api.Endpoints.Public.OpenApiMetadata;

public class PublicEndpointsTests
{
    [Fact]
    public void UsePublicEndpoints_ShouldMapExpectedEvaluateRoutes()
    {
        var builder = WebApplication.CreateBuilder();
        var app = builder.Build();

        app.UsePublicEndpoints();

        var endpoints = ((IEndpointRouteBuilder)app).DataSources
            .SelectMany(dataSource => dataSource.Endpoints)
            .OfType<RouteEndpoint>()
            .ToList();

        var routePatterns = endpoints
            .Select(endpoint => endpoint.RoutePattern.RawText)
            .OrderBy(pattern => pattern, StringComparer.OrdinalIgnoreCase)
            .ToList();

        endpoints.Count.ShouldBe(4);

        routePatterns.ShouldBe(
        [
            "/",
            "evaluate",
            "evaluate/{groupName}",
            "evaluate/{groupName}/{flagName}",
        ]);

        var getAllEndpoint = endpoints.Single(endpoint => endpoint.RoutePattern.RawText == "evaluate");
        getAllEndpoint.Metadata.GetMetadata<IEndpointNameMetadata>()?.EndpointName
            .ShouldBe(PublicOpenApiMetadata.GetAllFeatureFlagsRoute.Name);
        getAllEndpoint.Metadata.GetMetadata<IEndpointSummaryMetadata>()?.Summary
            .ShouldBe(PublicOpenApiMetadata.GetAllFeatureFlagsRoute.Summary);
        getAllEndpoint.Metadata.GetMetadata<IEndpointDescriptionMetadata>()?.Description
            .ShouldBe(PublicOpenApiMetadata.GetAllFeatureFlagsRoute.Description);
        getAllEndpoint.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods.Single().ShouldBe(HttpMethods.Get);

        var groupEndpoint = endpoints.Single(endpoint => endpoint.RoutePattern.RawText == "evaluate/{groupName}");
        groupEndpoint.Metadata.GetMetadata<IEndpointNameMetadata>()?.EndpointName
            .ShouldBe(PublicOpenApiMetadata.GetFeatureFlagGroupStatusRoute.Name);
        groupEndpoint.Metadata.GetMetadata<IEndpointSummaryMetadata>()?.Summary
            .ShouldBe(PublicOpenApiMetadata.GetFeatureFlagGroupStatusRoute.Summary);
        groupEndpoint.Metadata.GetMetadata<IEndpointDescriptionMetadata>()?.Description
            .ShouldBe(PublicOpenApiMetadata.GetFeatureFlagGroupStatusRoute.Description);
        groupEndpoint.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods.Single().ShouldBe(HttpMethods.Get);

        var flagEndpoint = endpoints.Single(endpoint => endpoint.RoutePattern.RawText == "evaluate/{groupName}/{flagName}");
        flagEndpoint.Metadata.GetMetadata<IEndpointNameMetadata>()?.EndpointName
            .ShouldBe(PublicOpenApiMetadata.GetFeatureFlagStatusRoute.Name);
        flagEndpoint.Metadata.GetMetadata<IEndpointSummaryMetadata>()?.Summary
            .ShouldBe(PublicOpenApiMetadata.GetFeatureFlagStatusRoute.Summary);
        flagEndpoint.Metadata.GetMetadata<IEndpointDescriptionMetadata>()?.Description
            .ShouldBe(PublicOpenApiMetadata.GetFeatureFlagStatusRoute.Description);
        flagEndpoint.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods.Single().ShouldBe(HttpMethods.Get);
    }

    [Fact]
    public async Task GetAllFeatureFlags_ShouldReturnOkResultFromService()
    {
        var service = Substitute.For<IFeatureFlagService>();
        service.GetAll(Arg.Any<CancellationToken>())
            .Returns(
            [
                new FeatureFlagGroupStatusResult
                {
                    GroupName = "payments",
                    GroupEnabled = true,
                    Success = true,
                    Features = [new FeatureFlagStatus { FlagName = "new-ui", FlagEnabled = true }],
                },
            ]);

        var method = typeof(PublicEndpoints).GetMethod(
            "GetAllFeatureFlagsRoute",
            BindingFlags.NonPublic | BindingFlags.Static);

        method.ShouldNotBeNull();

        var task = (Task<IResult>)method.Invoke(null, [service, TestContext.Current.CancellationToken])!;
        var result = await task;
        var okResult = result.ShouldBeOfType<Ok<List<FeatureFlagGroupStatusResult>>>();

        okResult.Value.ShouldNotBeNull();
        okResult.Value.Count.ShouldBe(1);
        okResult.Value[0].GroupName.ShouldBe("payments");
        okResult.Value[0].GroupEnabled.ShouldBeTrue();
        okResult.Value[0].Success.ShouldBeTrue();
        okResult.Value[0].Features.Count.ShouldBe(1);
        okResult.Value[0].Features[0].FlagName.ShouldBe("new-ui");
        okResult.Value[0].Features[0].FlagEnabled.ShouldBeTrue();
    }

    [Fact]
    public async Task GetFeatureFlagStatus_ShouldReturnOkResultFromService()
    {
        var service = Substitute.For<IFeatureFlagService>();
        service.GetFeatureFlagStatus(Arg.Any<GetFeatureFlagStatus>(), Arg.Any<CancellationToken>())
            .Returns(new FeatureFlagStatusResult() { FlagName = "new-ui", FlagEnabled = true, Success = true });

        var method = typeof(PublicEndpoints).GetMethod(
            "GetFeatureFlagStatusRoute",
            BindingFlags.NonPublic | BindingFlags.Static);

        var request =
            new GetFeatureFlagStatus { GroupName = "payments", FlagName = "new-ui", EnvironmentName = "prod", };

        method.ShouldNotBeNull();

        var task = (Task<IResult>)method.Invoke(null, [request, service, TestContext.Current.CancellationToken])!;
        var result = await task;
        var okResult = result.ShouldBeOfType<Ok<FeatureFlagStatusResult>>();

        okResult.Value.ShouldNotBeNull();
        okResult.Value.FlagName.ShouldBe("new-ui");
        okResult.Value.FlagEnabled.ShouldBeTrue();
        okResult.Value.Success.ShouldBeTrue();
    }

    [Fact]
    public async Task GetFeatureFlagGroupStatus_ShouldReturnOkResultFromService()
    {
        var service = Substitute.For<IFeatureFlagService>();
        service.GetFeatureFlagGroupStatus(Arg.Any<GetFeatureFlagGroupStatus>(), Arg.Any<CancellationToken>())
            .Returns(new FeatureFlagGroupStatusResult()
            {
                GroupName = "payments",
                GroupEnabled = true,
                Success = true,
                Features =
                [
                    new FeatureFlagStatus() { FlagName = "new-ui-1", FlagEnabled = true },
                    new FeatureFlagStatus() { FlagName = "new-ui-2", FlagEnabled = false },
                ],
            });

        var method = typeof(PublicEndpoints).GetMethod(
            "GetFeatureFlagGroupStatusRoute",
            BindingFlags.NonPublic | BindingFlags.Static);

        var request =
            new GetFeatureFlagGroupStatus() { GroupName = "payments", EnvironmentName = "prod", ProductName = "LIS" };

        method.ShouldNotBeNull();

        var task = (Task<IResult>)method.Invoke(null, [request, service, TestContext.Current.CancellationToken])!;
        var result = await task;
        var okResult = result.ShouldBeOfType<Ok<FeatureFlagGroupStatusResult>>();

        okResult.Value.ShouldNotBeNull();
        okResult.Value.GroupName.ShouldBe("payments");
        okResult.Value.GroupEnabled.ShouldBeTrue();
        okResult.Value.Success.ShouldBeTrue();

        okResult.Value.Features.ShouldNotBeNull();
        okResult.Value.Features.Count.ShouldBe(2);
        okResult.Value.Features[0].FlagName.ShouldBe("new-ui-1");
        okResult.Value.Features[0].FlagEnabled.ShouldBeTrue();
        okResult.Value.Features[1].FlagName.ShouldBe("new-ui-2");
        okResult.Value.Features[1].FlagEnabled.ShouldBeFalse();
    }

    [Fact]
    public async Task GetRoot_ShouldAdvertiseEveryMappedRoute()
    {
        var app = WebApplication.CreateBuilder().Build();
        app.UseHealthEndpoints();
        app.UsePublicEndpoints();
        app.UseResourceEndpoints();
        var mappedRoutes = ((IEndpointRouteBuilder)app).DataSources
            .SelectMany(dataSource => dataSource.Endpoints)
            .OfType<RouteEndpoint>()
            .Select(endpoint => endpoint.RoutePattern.RawText!)
            .Where(pattern => pattern != RouteNames.Root)
            .Select(pattern => "/" + pattern.Replace(":guid", string.Empty, StringComparison.Ordinal));

        var method = typeof(PublicEndpoints).GetMethod("GetRootRoute", BindingFlags.NonPublic | BindingFlags.Static);
        method.ShouldNotBeNull();
        var result = await (Task<IResult>)method.Invoke(null, [])!;
        var operations = result.ShouldBeOfType<Ok<ServiceRootResponse>>().Value!.Operations;

        operations.Select(operation => operation.Href).ShouldBe(mappedRoutes, ignoreOrder: true);
        operations.ShouldAllBe(operation => operation.Method == HttpMethods.Get);
        operations.Select(operation => operation.Name).ShouldBeUnique();
    }
}
