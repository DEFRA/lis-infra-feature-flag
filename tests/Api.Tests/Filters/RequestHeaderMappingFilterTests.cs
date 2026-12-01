// <copyright file="RequestHeaderMappingFilterTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Api.Tests.Filters;

using Defra.Livestock.Infra.FeatureFlag.Api.Filters;
using Defra.Livestock.Infra.FeatureFlag.Api.Middleware.Headers;
using Defra.Livestock.Infra.FeatureFlag.Models.Requests.FeatureFlags;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NSubstitute;

public class RequestHeaderMappingFilterTests
{
    private readonly RequestHeaderMappingFilter<GetFeatureFlagStatus> sut = new();

    [Fact]
    public async Task InvokeAsync_ShouldReturnBadRequest_WhenArgumentIsMissing()
    {
        var next = Substitute.For<EndpointFilterDelegate>();

        var result = await sut.InvokeAsync(
            new DefaultEndpointFilterInvocationContext(new DefaultHttpContext(), "not-a-request"),
            next);

        result.ShouldBeOfType<BadRequest<string>>().Value.ShouldBe("Invalid request.");
        await next.DidNotReceiveWithAnyArgs().Invoke(default!);
    }

    [Fact]
    public async Task InvokeAsync_ShouldMapProductAndEnvironmentHeaders_WhenPresent()
    {
        var request = CreateRequest();
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers[RequestHeaderNames.ProductName] = "LIS";
        httpContext.Request.Headers[RequestHeaderNames.EnvironmentName] = "dev";
        var expected = new object();

        var result = await sut.InvokeAsync(
            new DefaultEndpointFilterInvocationContext(httpContext, request),
            _ => ValueTask.FromResult<object?>(expected));

        result.ShouldBeSameAs(expected);
        request.ProductName.ShouldBe("LIS");
        request.EnvironmentName.ShouldBe("dev");
    }

    [Fact]
    public async Task InvokeAsync_ShouldLeaveValuesUnchanged_WhenHeadersAreAbsent()
    {
        var request = CreateRequest();
        request.ProductName = "existing-product";
        request.EnvironmentName = "existing-environment";
        var next = Substitute.For<EndpointFilterDelegate>();

        await sut.InvokeAsync(new DefaultEndpointFilterInvocationContext(new DefaultHttpContext(), request), next);

        request.ProductName.ShouldBe("existing-product");
        request.EnvironmentName.ShouldBe("existing-environment");
        await next.ReceivedWithAnyArgs(1).Invoke(default!);
    }

    private static GetFeatureFlagStatus CreateRequest() =>
        new() { GroupName = "payments", FlagName = "new-ui" };
}
