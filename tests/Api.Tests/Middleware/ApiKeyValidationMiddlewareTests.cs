// <copyright file="ApiKeyValidationMiddlewareTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Api.Tests.Middleware;

using System.Text.Json;
using Defra.Livestock.Infra.FeatureFlag.Api.MetaData;
using Defra.Livestock.Infra.FeatureFlag.Api.Middleware;
using Defra.Livestock.Infra.FeatureFlag.Api.Middleware.Headers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Logging;
using NSubstitute;

public class ApiKeyValidationMiddlewareTests
{
    private readonly ILogger<ApiKeyValidationMiddleware> logger = Substitute.For<ILogger<ApiKeyValidationMiddleware>>();

    [Fact]
    public async Task InvokeAsync_WithNoEndpoint_CallsNextWithoutCheckingKey()
    {
        var middleware = new ApiKeyValidationMiddleware("test", logger);
        var context = new DefaultHttpContext();
        var nextCalled = false;

        await middleware.InvokeAsync(context, _ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });

        nextCalled.ShouldBeTrue();
        context.Response.StatusCode.ShouldBe(StatusCodes.Status200OK);
    }

    [Fact]
    public async Task InvokeAsync_WithIgnoreApiKeyCheck_CallsNextWithoutCheckingKey()
    {
        var middleware = new ApiKeyValidationMiddleware("test", logger);
        var context = CreateContext(apiKey: null, new IgnoreApiKeyCheck());
        var nextCalled = false;

        await middleware.InvokeAsync(context, _ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });

        nextCalled.ShouldBeTrue();
        context.Response.StatusCode.ShouldBe(StatusCodes.Status200OK);
    }

    [Theory]
    [InlineData(null, "missing_header", "Header x-api-key is required.")]
    [InlineData("", "missing_header", "Header x-api-key is required.")]
    [InlineData("   ", "missing_header", "Header x-api-key is required.")]
    [InlineData("invalid", "invalid_api_key", "Header x-api-key is not valid.")]
    [InlineData("TEST", "invalid_api_key", "Header x-api-key is not valid.")]
    public async Task InvokeAsync_WithMissingOrInvalidKey_ReturnsBadRequestWithoutCallingNext(
        string? apiKey,
        string expectedCode,
        string expectedMessage)
    {
        var middleware = new ApiKeyValidationMiddleware("test", logger);
        var context = CreateContext(apiKey);
        var nextCalled = false;

        await middleware.InvokeAsync(context, _ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });

        nextCalled.ShouldBeFalse();
        context.Response.StatusCode.ShouldBe(StatusCodes.Status400BadRequest);

        context.Response.Body.Position = 0;
        using var payload = await JsonDocument.ParseAsync(
            context.Response.Body,
            cancellationToken: TestContext.Current.CancellationToken);
        var error = payload.RootElement.GetProperty("error");
        error.GetProperty("code").GetString().ShouldBe(expectedCode);
        error.GetProperty("message").GetString().ShouldBe(expectedMessage);
    }

    [Fact]
    public async Task InvokeAsync_WithValidKey_CallsNext()
    {
        var middleware = new ApiKeyValidationMiddleware("test", logger);
        var context = CreateContext("test");
        var nextCalled = false;

        await middleware.InvokeAsync(context, _ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });

        nextCalled.ShouldBeTrue();
        context.Response.StatusCode.ShouldBe(StatusCodes.Status200OK);
    }

    [Fact]
    public async Task InvokeAsync_WhenExceptionThrown_LogsErrorAndReThrows()
    {
        logger.IsEnabled(LogLevel.Error).Returns(true);
        var middleware = new ApiKeyValidationMiddleware("test", logger);
        var context = CreateContext("test");
        var exception = new InvalidOperationException("Test exception");

        var thrown = await Should.ThrowAsync<InvalidOperationException>(
            () => middleware.InvokeAsync(context, _ => throw exception));

        thrown.ShouldBeSameAs(exception);
        logger.ReceivedCalls().ShouldContain(call =>
            call.GetMethodInfo().Name == nameof(ILogger.Log) &&
            (LogLevel)call.GetArguments()[0]! == LogLevel.Error &&
            call.GetArguments()[3] == exception);
    }

    private static DefaultHttpContext CreateContext(string? apiKey, params object[] endpointMetadata)
    {
        var endpointFeature = Substitute.For<IEndpointFeature>();
        endpointFeature.Endpoint = new Endpoint(null, new EndpointMetadataCollection(endpointMetadata), "fake endpoint");

        var context = new DefaultHttpContext { Response = { Body = new MemoryStream() } };
        context.Features.Set(endpointFeature);

        if (apiKey is not null)
        {
            context.Request.Headers[RequestHeaderNames.ApiKey] = apiKey;
        }

        return context;
    }
}
