// <copyright file="ValidationFilterTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Api.Tests.Filters;

using Defra.Livestock.Infra.FeatureFlag.Api.Filters;
using Defra.Livestock.Infra.FeatureFlag.Models.Requests.FeatureFlags;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NSubstitute;

public class ValidationFilterTests
{
    private readonly IValidator<GetFeatureFlagGroupStatus> validator =
        Substitute.For<IValidator<GetFeatureFlagGroupStatus>>();

    [Fact]
    public async Task InvokeAsync_ShouldReturnBadRequest_WhenArgumentIsMissing()
    {
        var sut = new ValidationFilter<GetFeatureFlagGroupStatus>(validator);
        var next = Substitute.For<EndpointFilterDelegate>();

        var result = await sut.InvokeAsync(CreateContext("not-a-request"), next);

        result.ShouldBeOfType<BadRequest<string>>().Value.ShouldBe("Invalid request.");
        await next.DidNotReceiveWithAnyArgs().Invoke(default!);
        await validator.DidNotReceiveWithAnyArgs().ValidateAsync(default!, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task InvokeAsync_ShouldReturnUnprocessableEntity_WhenValidationFails()
    {
        var request = new GetFeatureFlagGroupStatus { GroupName = string.Empty };
        validator.ValidateAsync(request, Arg.Any<CancellationToken>())
            .Returns(new ValidationResult([new ValidationFailure("GroupName", "Group name is required.")]));
        var sut = new ValidationFilter<GetFeatureFlagGroupStatus>(validator);
        var next = Substitute.For<EndpointFilterDelegate>();

        var result = await sut.InvokeAsync(CreateContext(request), next);

        var errors = result.ShouldBeOfType<UnprocessableEntity<IDictionary<string, string[]>>>().Value;
        errors.ShouldNotBeNull();
        errors["GroupName"].ShouldBe(["Group name is required."]);
        await next.DidNotReceiveWithAnyArgs().Invoke(default!);
    }

    [Fact]
    public async Task InvokeAsync_ShouldCallNext_WhenValidationPasses()
    {
        var request = new GetFeatureFlagGroupStatus { GroupName = "payments" };
        validator.ValidateAsync(request, Arg.Any<CancellationToken>()).Returns(new ValidationResult());
        var sut = new ValidationFilter<GetFeatureFlagGroupStatus>(validator);
        var expected = new object();

        var result = await sut.InvokeAsync(CreateContext(request), _ => ValueTask.FromResult<object?>(expected));

        result.ShouldBeSameAs(expected);
    }

    private static DefaultEndpointFilterInvocationContext CreateContext(params object[] arguments) =>
        new(new DefaultHttpContext(), arguments);
}
