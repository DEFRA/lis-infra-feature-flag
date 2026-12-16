// <copyright file="ResourceEndpointsTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Api.Tests.Endpoints.Resources;

using System.Reflection;
using Defra.Livestock.Infra.FeatureFlag.Api.Endpoints.Resources;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Products;
using Defra.Livestock.Infra.FeatureFlag.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Routing;
using NSubstitute;

public class ResourceEndpointsTests
{
    [Fact]
    public void UseResourceEndpoints_ShouldMapListAndByIdRoutesForEveryResource()
    {
        var app = WebApplication.CreateBuilder().Build();

        app.UseResourceEndpoints();

        var endpoints = ((IEndpointRouteBuilder)app).DataSources
            .SelectMany(dataSource => dataSource.Endpoints)
            .OfType<RouteEndpoint>()
            .ToDictionary(
                endpoint => endpoint.RoutePattern.RawText!,
                endpoint => endpoint.Metadata.GetMetadata<IEndpointNameMetadata>()!.EndpointName);

        endpoints.ShouldBe(
            new Dictionary<string, string>
            {
                ["product"] = OpenApiMetadata.GetProducts.Name,
                ["product/{productId:guid}"] = OpenApiMetadata.GetProduct.Name,
                ["role"] = OpenApiMetadata.GetRoles.Name,
                ["role/{roleId:guid}"] = OpenApiMetadata.GetRole.Name,
                ["environment"] = OpenApiMetadata.GetEnvironments.Name,
                ["environment/{environmentId:guid}"] = OpenApiMetadata.GetEnvironment.Name,
                ["group"] = OpenApiMetadata.GetGroups.Name,
                ["group/{groupId:guid}"] = OpenApiMetadata.GetGroup.Name,
                ["flag"] = OpenApiMetadata.GetFlags.Name,
                ["flag/{flagId:guid}"] = OpenApiMetadata.GetFlag.Name,
                ["status"] = OpenApiMetadata.GetStatuses.Name,
                ["status/{statusId:guid}"] = OpenApiMetadata.GetStatus.Name,
            },
            ignoreOrder: true);
    }

    [Theory]
    [InlineData("GetProductsRoute", "GetProducts")]
    [InlineData("GetRolesRoute", "GetRoles")]
    [InlineData("GetEnvironmentsRoute", "GetEnvironments")]
    [InlineData("GetGroupsRoute", "GetGroups")]
    [InlineData("GetFlagsRoute", "GetFlags")]
    [InlineData("GetStatusesRoute", "GetStatuses")]
    public async Task ListRoute_ShouldReturnOkResultFromMatchingServiceMethod(string routeMethod, string serviceMethod)
    {
        var service = Substitute.For<IResourceService>();

        var result = await InvokeRoute(routeMethod, service, TestContext.Current.CancellationToken);

        result.ShouldBeAssignableTo<IStatusCodeHttpResult>()!.StatusCode.ShouldBe(StatusCodes.Status200OK);
        service.ReceivedCalls().ShouldHaveSingleItem().GetMethodInfo().Name.ShouldBe(serviceMethod);
    }

    [Fact]
    public async Task ByIdRoute_ShouldReturnOkResult_WhenFound()
    {
        var productId = Guid.NewGuid();
        var service = Substitute.For<IResourceService>();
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

    [Theory]
    [InlineData("GetProductRoute", "GetProduct")]
    [InlineData("GetRoleRoute", "GetRole")]
    [InlineData("GetEnvironmentRoute", "GetEnvironment")]
    [InlineData("GetGroupRoute", "GetGroup")]
    [InlineData("GetFlagRoute", "GetFlag")]
    [InlineData("GetStatusRoute", "GetStatus")]
    public async Task ByIdRoute_ShouldReturnNotFound_WhenServiceFindsNothing(string routeMethod, string serviceMethod)
    {
        var id = Guid.NewGuid();

        // An unconfigured substitute returns null for every lookup.
        var service = Substitute.For<IResourceService>();

        var result = await InvokeRoute(routeMethod, id, service, TestContext.Current.CancellationToken);

        result.ShouldBeOfType<NotFound>();
        var call = service.ReceivedCalls().ShouldHaveSingleItem();
        call.GetMethodInfo().Name.ShouldBe(serviceMethod);
        call.GetArguments()[0].ShouldBe(id);
    }

    private static Task<IResult> InvokeRoute(string methodName, params object[] arguments)
    {
        var method = typeof(ResourceEndpoints).GetMethod(methodName, BindingFlags.NonPublic | BindingFlags.Static);

        method.ShouldNotBeNull();

        return (Task<IResult>)method.Invoke(null, arguments)!;
    }
}
