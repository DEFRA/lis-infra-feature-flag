// <copyright file="GetFeatureFlagStatusValidatorTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Models.Tests.Requests;

using Defra.Livestock.Infra.FeatureFlag.Models.Requests.FeatureFlags;
using FluentValidation.TestHelper;

public class GetFeatureFlagStatusValidatorTests
{
    private readonly GetFeatureFlagStatusValidator validator = new();

    [Fact]
    public void Should_Have_Error_When_ProductName_Is_Null()
    {
        var model = CreateValidRequest();

        model.ProductName = null;

        var result = validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.ProductName);
    }

    [Fact]
    public void Should_Have_Error_When_ProductName_Is_Empty()
    {
        var model = CreateValidRequest();

        model.ProductName = string.Empty;

        var result = validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.ProductName);
    }

    [Fact]
    public void Should_Have_Error_When_ProductName_Is_WhiteSpace()
    {
        var model = CreateValidRequest();

        model.ProductName = "   ";

        var result = validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.ProductName);
    }

    [Fact]
    public void Should_Have_Error_When_ProductName_Exceeds_50_Characters()
    {
        var model = CreateValidRequest();

        model.ProductName = new string('a', 51);

        var result = validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.ProductName);
    }

    [Fact]
    public void Should_Have_Error_When_EnvironmentName_Is_Null()
    {
        var model = CreateValidRequest();

        model.EnvironmentName = null;

        var result = validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.EnvironmentName);
    }

    [Fact]
    public void Should_Have_Error_When_EnvironmentName_Is_Empty()
    {
        var model = CreateValidRequest();

        model.EnvironmentName = string.Empty;

        var result = validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.EnvironmentName);
    }

    [Fact]
    public void Should_Have_Error_When_EnvironmentName_Is_WhiteSpace()
    {
        var model = CreateValidRequest();

        model.EnvironmentName = "   ";

        var result = validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.EnvironmentName);
    }

    [Fact]
    public void Should_Have_Error_When_EnvironmentName_Exceeds_10_Characters()
    {
        var model = CreateValidRequest();

        model.EnvironmentName = new string('a', 11);

        var result = validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.EnvironmentName);
    }

    [Theory]
    [InlineData("dev")]
    [InlineData("test")]
    [InlineData("perf-test")]
    [InlineData("ext-test")]
    [InlineData("prod")]
    public void Should_Not_Have_Error_When_EnvironmentName_Constraint_Valid(string environmentName)
    {
        var model = CreateValidRequest();

        model.EnvironmentName = environmentName;

        var result = validator.TestValidate(model);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("das")]
    [InlineData("23424")]
    [InlineData("Production")]
    [InlineData("y8594")]
    public void Should_Have_Error_When_EnvironmentName_Constraint_Invalid(string environmentName)
    {
        var model = CreateValidRequest();

        model.EnvironmentName = environmentName;

        var result = validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.EnvironmentName);
    }

    [Fact]
    public void Should_Have_Error_When_GroupName_Is_Empty()
    {
        var model = CreateValidRequest();

        model.GroupName = string.Empty;

        var result = validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.GroupName);
    }

    [Fact]
    public void Should_Have_Error_When_GroupName_Is_WhiteSpace()
    {
        var model = CreateValidRequest();

        model.GroupName = "   ";

        var result = validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.GroupName);
    }

    [Fact]
    public void Should_Have_Error_When_GroupName_Exceeds_100_Characters()
    {
        var model = CreateValidRequest();

        model.GroupName = new string('a', 101);

        var result = validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.GroupName);
    }

    [Fact]
    public void Should_Have_Error_When_FlagName_Is_Empty()
    {
        var model = CreateValidRequest();

        model.FlagName = string.Empty;

        var result = validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.FlagName);
    }

    [Fact]
    public void Should_Have_Error_When_FlagName_Is_WhiteSpace()
    {
        var model = CreateValidRequest();

        model.FlagName = "   ";

        var result = validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.FlagName);
    }

    [Fact]
    public void Should_Have_Error_When_FlagName_Exceeds_100_Characters()
    {
        var model = CreateValidRequest();

        model.FlagName = new string('a', 101);

        var result = validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.FlagName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("admin")]
    public void Should_Not_Have_Error_When_RoleName_Is_Absent_Or_Valid(string? roleName)
    {
        var model = CreateValidRequest();

        model.RoleName = roleName;

        validator.TestValidate(model).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Have_Error_When_RoleName_Exceeds_100_Characters()
    {
        var model = CreateValidRequest();

        model.RoleName = new string('a', 101);

        validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.RoleName);
    }

    [Fact]
    public void Should_Not_Have_Error_When_Model_Is_Valid()
    {
        var model = CreateValidRequest();

        var result = validator.TestValidate(model);

        result.ShouldNotHaveAnyValidationErrors();
    }

    private static GetFeatureFlagStatus CreateValidRequest() =>
        new GetFeatureFlagStatus()
        {
            EnvironmentName = "prod",
            ProductName = "LIS",
            GroupName = "payments",
            FlagName = "flag-1",
        };
}
