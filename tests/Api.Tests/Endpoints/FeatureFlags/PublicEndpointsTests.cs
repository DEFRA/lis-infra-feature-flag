// <copyright file="PublicEndpointsTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Api.Tests.Endpoints.FeatureFlags;

using System.Reflection;
using Defra.Livestock.Infra.FeatureFlag.Api.Endpoints.Public;
using Defra.Livestock.Infra.FeatureFlag.Models.Requests.FeatureFlags;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.FeatureFlags;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.FeatureFlags.Common;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Products;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Roles;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Root;
using Defra.Livestock.Infra.FeatureFlag.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Routing;
using NSubstitute;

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

        endpoints.Count.ShouldBe(7);

        routePatterns.ShouldBe(
        [
            "/",
            "evaluate",
            "evaluate/{groupName}",
            "evaluate/{groupName}/{flagName}",
            "product",
            "product/{productId:guid}",
            "roles",
        ]);

        var rolesEndpoint = endpoints.Single(endpoint => endpoint.RoutePattern.RawText == "roles");
        rolesEndpoint.Metadata.GetMetadata<IEndpointNameMetadata>()?.EndpointName
            .ShouldBe(OpenApiMetadata.GetRolesRoute.Name);
        rolesEndpoint.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods.Single().ShouldBe(HttpMethods.Get);

        var getAllEndpoint = endpoints.Single(endpoint => endpoint.RoutePattern.RawText == "evaluate");
        getAllEndpoint.Metadata.GetMetadata<IEndpointNameMetadata>()?.EndpointName
            .ShouldBe(OpenApiMetadata.GetAllFeatureFlagsRoute.Name);
        getAllEndpoint.Metadata.GetMetadata<IEndpointSummaryMetadata>()?.Summary
            .ShouldBe(OpenApiMetadata.GetAllFeatureFlagsRoute.Summary);
        getAllEndpoint.Metadata.GetMetadata<IEndpointDescriptionMetadata>()?.Description
            .ShouldBe(OpenApiMetadata.GetAllFeatureFlagsRoute.Description);
        getAllEndpoint.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods.Single().ShouldBe(HttpMethods.Get);

        var groupEndpoint = endpoints.Single(endpoint => endpoint.RoutePattern.RawText == "evaluate/{groupName}");
        groupEndpoint.Metadata.GetMetadata<IEndpointNameMetadata>()?.EndpointName
            .ShouldBe(OpenApiMetadata.GetFeatureFlagGroupStatusRoute.Name);
        groupEndpoint.Metadata.GetMetadata<IEndpointSummaryMetadata>()?.Summary
            .ShouldBe(OpenApiMetadata.GetFeatureFlagGroupStatusRoute.Summary);
        groupEndpoint.Metadata.GetMetadata<IEndpointDescriptionMetadata>()?.Description
            .ShouldBe(OpenApiMetadata.GetFeatureFlagGroupStatusRoute.Description);
        groupEndpoint.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods.Single().ShouldBe(HttpMethods.Get);

        var flagEndpoint = endpoints.Single(endpoint => endpoint.RoutePattern.RawText == "evaluate/{groupName}/{flagName}");
        flagEndpoint.Metadata.GetMetadata<IEndpointNameMetadata>()?.EndpointName
            .ShouldBe(OpenApiMetadata.GetFeatureFlagStatusRoute.Name);
        flagEndpoint.Metadata.GetMetadata<IEndpointSummaryMetadata>()?.Summary
            .ShouldBe(OpenApiMetadata.GetFeatureFlagStatusRoute.Summary);
        flagEndpoint.Metadata.GetMetadata<IEndpointDescriptionMetadata>()?.Description
            .ShouldBe(OpenApiMetadata.GetFeatureFlagStatusRoute.Description);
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
    public async Task GetProducts_ShouldReturnOkResultFromService()
    {
        var service = Substitute.For<IFeatureFlagService>();
        var response = new ProductsResponse
        {
            Products = [],
            Links = new CollectionLinks { Self = new LinkResource { Href = "/product" } },
        };
        service.GetProducts(Arg.Any<CancellationToken>()).Returns(response);

        var result = await InvokeRoute("GetProductsRoute", service, TestContext.Current.CancellationToken);

        result.ShouldBeOfType<Ok<ProductsResponse>>().Value.ShouldBeSameAs(response);
    }

    [Fact]
    public async Task GetProduct_ShouldReturnOkResult_WhenProductExists()
    {
        var productId = Guid.NewGuid();
        var service = Substitute.For<IFeatureFlagService>();
        var response = new ProductResponse
        {
            Id = productId,
            Name = "LIS",
            Links = new ProductLinks { Self = new LinkResource { Href = $"/product/{productId:D}" } },
        };
        service.GetProduct(productId, Arg.Any<CancellationToken>()).Returns(response);

        var result = await InvokeRoute("GetProductRoute", productId, service, TestContext.Current.CancellationToken);

        result.ShouldBeOfType<Ok<ProductResponse>>().Value.ShouldBeSameAs(response);
    }

    [Fact]
    public async Task GetProduct_ShouldReturnNotFound_WhenProductDoesNotExist()
    {
        var service = Substitute.For<IFeatureFlagService>();
        service.GetProduct(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((ProductResponse?)null);

        var result = await InvokeRoute("GetProductRoute", Guid.NewGuid(), service, TestContext.Current.CancellationToken);

        result.ShouldBeOfType<NotFound>();
    }

    [Fact]
    public async Task GetRoles_ShouldReturnOkResultFromService()
    {
        var service = Substitute.For<IFeatureFlagService>();
        var response = new RolesResponse
        {
            Roles = [new RoleResponse { Id = Guid.NewGuid(), Name = "admin" }],
            Links = new CollectionLinks { Self = new LinkResource { Href = "/roles" } },
        };
        service.GetRoles(Arg.Any<CancellationToken>()).Returns(response);

        var method = typeof(PublicEndpoints).GetMethod(
            "GetRolesRoute",
            BindingFlags.NonPublic | BindingFlags.Static);

        method.ShouldNotBeNull();

        var task = (Task<IResult>)method.Invoke(null, [service, TestContext.Current.CancellationToken])!;
        var result = await task;
        var okResult = result.ShouldBeOfType<Ok<RolesResponse>>();

        okResult.Value.ShouldBeSameAs(response);
    }

    [Fact]
    public async Task GetRoot_ShouldAdvertiseRolesOperation()
    {
        var method = typeof(PublicEndpoints).GetMethod(
            "GetRootRoute",
            BindingFlags.NonPublic | BindingFlags.Static);

        method.ShouldNotBeNull();

        var result = await (Task<IResult>)method.Invoke(null, [])!;
        var okResult = result.ShouldBeOfType<Ok<ServiceRootResponse>>();

        var rolesOperation = okResult.Value!.Operations.Single(operation => operation.Name == "GetRoles");
        rolesOperation.Method.ShouldBe(HttpMethods.Get);
        rolesOperation.Href.ShouldBe("/roles");
    }

    private static Task<IResult> InvokeRoute(string methodName, params object[] arguments)
    {
        var method = typeof(PublicEndpoints).GetMethod(methodName, BindingFlags.NonPublic | BindingFlags.Static);

        method.ShouldNotBeNull();

        return (Task<IResult>)method.Invoke(null, arguments)!;
    }
}
