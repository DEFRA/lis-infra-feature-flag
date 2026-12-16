// <copyright file="CorrelationIdValidationMiddlewareTests.cs" company="Defra">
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

public class CorrelationIdValidationMiddlewareTests
{
    private readonly ILogger<CorrelationIdValidationMiddleware> logger =
        Substitute.For<ILogger<CorrelationIdValidationMiddleware>>();

    [Fact]
    public async Task InvokeAsync_WithNoEndpoint_CallsNextWithoutCheckingHeader()
    {
        var middleware = new CorrelationIdValidationMiddleware(logger);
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
    public async Task InvokeAsync_WithIgnoreCorrelationIdCheck_CallsNextWithoutCheckingHeader()
    {
        var middleware = new CorrelationIdValidationMiddleware(logger);
        var context = CreateContext(correlationId: null, new IgnoreCorrelationIdCheck());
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
    [InlineData("test-correlation-id")]
    [InlineData("\"quoted-id\"")]
    public async Task InvokeAsync_WithCorrelationIdHeader_CallsNext(string correlationId)
    {
        var middleware = new CorrelationIdValidationMiddleware(logger);
        var context = CreateContext(correlationId);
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
    [InlineData(null)]
    [InlineData("   ")]
    [InlineData("\"\"")]
    [InlineData("''")]
    public async Task InvokeAsync_WithMissingOrBlankCorrelationId_ReturnsBadRequestWithoutCallingNext(
        string? correlationId)
    {
        var middleware = new CorrelationIdValidationMiddleware(logger);
        var context = CreateContext(correlationId);
        var nextCalled = false;

        await middleware.InvokeAsync(context, _ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });

        nextCalled.ShouldBeFalse();
        context.Response.StatusCode.ShouldBe(StatusCodes.Status400BadRequest);
        context.Response.ContentType.ShouldBe("application/json");

        context.Response.Body.Position = 0;
        using var payload = await JsonDocument.ParseAsync(
            context.Response.Body,
            cancellationToken: TestContext.Current.CancellationToken);
        var error = payload.RootElement.GetProperty("error");
        error.GetProperty("code").GetString().ShouldBe("missing_header");
        error.GetProperty("message").GetString().ShouldBe($"Header {RequestHeaderNames.CorrelationId} is required.");
    }

    [Fact]
    public async Task InvokeAsync_WhenExceptionThrown_LogsErrorAndReThrows()
    {
        logger.IsEnabled(LogLevel.Error).Returns(true);
        var middleware = new CorrelationIdValidationMiddleware(logger);
        var context = CreateContext("test-correlation-id");
        var exception = new InvalidOperationException("Test exception");

        var thrown = await Should.ThrowAsync<InvalidOperationException>(
            () => middleware.InvokeAsync(context, _ => throw exception));

        thrown.ShouldBeSameAs(exception);
        logger.ReceivedCalls().ShouldContain(call =>
            call.GetMethodInfo().Name == nameof(ILogger.Log) &&
            (LogLevel)call.GetArguments()[0]! == LogLevel.Error &&
            call.GetArguments()[3] == exception);
    }

    private static DefaultHttpContext CreateContext(string? correlationId, params object[] endpointMetadata)
    {
        var endpointFeature = Substitute.For<IEndpointFeature>();
        endpointFeature.Endpoint = new Endpoint(null, new EndpointMetadataCollection(endpointMetadata), "fake endpoint");

        var context = new DefaultHttpContext { Response = { Body = new MemoryStream() } };
        context.Features.Set(endpointFeature);

        if (correlationId is not null)
        {
            context.Request.Headers[RequestHeaderNames.CorrelationId] = correlationId;
        }

        return context;
    }
}
