// <copyright file="FeatureFlagServiceTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Services.Tests;

using System.Linq.Expressions;
using Defra.Livestock.Infra.FeatureFlag.Database.Domain;
using Defra.Livestock.Infra.FeatureFlag.Database.Entities;
using Defra.Livestock.Infra.FeatureFlag.Models.Requests.FeatureFlags;
using Defra.Livestock.Infra.FeatureFlag.Repositories.FeatureFlagStatuses;
using Defra.Livestock.Infra.FeatureFlag.Repositories.Products;
using Defra.Livestock.Infra.FeatureFlag.Repositories.Roles;
using Defra.Livestock.Sdk.Api.Strategies.Operations;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;
using NSubstitute;

public class FeatureFlagServiceTests
{
    private readonly IFeatureFlagStatusRepository repository;
    private readonly IProductRepository productRepository;
    private readonly IRoleRepository roleRepository;
    private readonly FeatureFlagService sut;

    public FeatureFlagServiceTests()
    {
        repository = Substitute.For<IFeatureFlagStatusRepository>();
        productRepository = Substitute.For<IProductRepository>();
        roleRepository = Substitute.For<IRoleRepository>();
        var logger = Substitute.For<ILogger<FeatureFlagService>>();
        var getFeatureFlagGroupStatusValidator = Substitute.For<IValidator<GetFeatureFlagGroupStatus>>();
        var getFeatureFlagStatusValidator = Substitute.For<IValidator<GetFeatureFlagStatus>>();

        getFeatureFlagGroupStatusValidator
            .ValidateAsync(Arg.Any<GetFeatureFlagGroupStatus>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new ValidationResult()));

        getFeatureFlagStatusValidator
            .ValidateAsync(Arg.Any<GetFeatureFlagStatus>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(new ValidationResult()));

        sut = new FeatureFlagService(
            repository,
            productRepository,
            roleRepository,
            new RepoStrategyFactory<FeatureFlagService>(),
            getFeatureFlagGroupStatusValidator,
            getFeatureFlagStatusValidator,
            logger);
    }

    [Fact]
    public async Task GetRoles_ShouldMapRolesAndCollectionLink()
    {
        var adminId = Guid.NewGuid();
        roleRepository.GetAll(Arg.Any<CancellationToken>())
            .Returns([new Roles { Id = adminId, Name = "admin", Description = "Administrators" }]);

        var result = await sut.GetRoles(TestContext.Current.CancellationToken);

        result.Roles.Count.ShouldBe(1);
        result.Roles[0].Id.ShouldBe(adminId);
        result.Roles[0].Name.ShouldBe("admin");
        result.Roles[0].Description.ShouldBe("Administrators");
        result.Links.Self.Href.ShouldBe("/roles");
    }

    [Fact]
    public async Task GetProducts_ShouldMapProductsWithSelfLinks()
    {
        var lisId = Guid.NewGuid();
        productRepository.GetAll(Arg.Any<CancellationToken>())
            .Returns([new Products { Id = lisId, Name = "LIS", Description = "Livestock Information System" }]);

        var result = await sut.GetProducts(TestContext.Current.CancellationToken);

        var product = result.Products.ShouldHaveSingleItem();
        product.Id.ShouldBe(lisId);
        product.Name.ShouldBe("LIS");
        product.Description.ShouldBe("Livestock Information System");
        product.Links.Self.Href.ShouldBe($"/product/{lisId:D}");
        result.Links.Self.Href.ShouldBe("/product");
    }

    [Fact]
    public async Task GetProduct_ShouldMapProduct_WhenFound()
    {
        var lisId = Guid.NewGuid();
        productRepository.GetById(lisId, Arg.Any<CancellationToken>())
            .Returns(new Products { Id = lisId, Name = "LIS" });

        var result = await sut.GetProduct(lisId, TestContext.Current.CancellationToken);

        result.ShouldNotBeNull();
        result.Id.ShouldBe(lisId);
        result.Name.ShouldBe("LIS");
        result.Links.Self.Href.ShouldBe($"/product/{lisId:D}");
    }

    [Fact]
    public async Task GetProduct_ShouldReturnNull_WhenNotFound()
    {
        productRepository.GetById(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Products?)null);

        var result = await sut.GetProduct(Guid.NewGuid(), TestContext.Current.CancellationToken);

        result.ShouldBeNull();
    }

    [Fact]
    public async Task GetAll_ShouldReportFlagsAsDisabled_WhenGroupIsDisabled()
    {
        ReturnStatuses(
            CreateStatus(flagName: null, environmentName: "Prod", manualEnabled: false),
            CreateStatus(flagName: "z-flag", environmentName: "Prod", manualEnabled: true),
            CreateStatus(flagName: "a-flag", environmentName: "Prod", manualEnabled: true));

        var result = await sut.GetAll(TestContext.Current.CancellationToken);

        var group = result.ShouldHaveSingleItem();
        group.GroupEnabled.ShouldBeFalse();
        group.Success.ShouldBeTrue();
        group.Features.Select(f => (f.FlagName, f.FlagEnabled)).ShouldBe([("a-flag", false), ("z-flag", false)]);
    }

    [Fact]
    public async Task GetAll_ShouldReturnGroupedFeatureFlagStatuses()
    {
        ReturnStatuses(
            CreateStatus(flagName: null, environmentName: "Prod", manualEnabled: true, groupName: "Payments"),
            CreateStatus(flagName: "payments-flag", environmentName: "Prod", manualEnabled: true, groupName: "Payments"),
            CreateStatus(flagName: null, environmentName: "Prod", manualEnabled: true, groupName: "Notifications"),
            CreateStatus(flagName: "notifications-flag", environmentName: "Prod", manualEnabled: false, groupName: "Notifications"));

        var result = await sut.GetAll(TestContext.Current.CancellationToken);

        result.Count.ShouldBe(2);

        result[0].GroupName.ShouldBe("Notifications");
        result[0].GroupEnabled.ShouldBeTrue();
        result[0].Success.ShouldBeTrue();
        result[0].Features.Select(f => (f.FlagName, f.FlagEnabled)).ShouldBe([("notifications-flag", false)]);

        result[1].GroupName.ShouldBe("Payments");
        result[1].GroupEnabled.ShouldBeTrue();
        result[1].Success.ShouldBeTrue();
        result[1].Features.Select(f => (f.FlagName, f.FlagEnabled)).ShouldBe([("payments-flag", true)]);
    }

    [Fact]
    public async Task GetFeatureFlagStatus_ShouldReturnDisabled_WhenGroupIsInactive()
    {
        repository.GetList(Arg.Any<Expression<Func<FeatureFlagStatuses, bool>>>(), Arg.Any<CancellationToken>())
            .Returns(
            [
                CreateFeatureFlagGroupStatusForProd(manualEnabled: false),
                CreateFeatureFlagAndStatusForProd(flagName: "NewUi", manualEnabled: true),
            ]);

        var result =
            await sut.GetFeatureFlagStatus(CreateGetFeatureFlagStatusRequest(), TestContext.Current.CancellationToken);

        result.FlagName.ShouldBe("NewUi");
        result.FlagEnabled.ShouldBeFalse();
        result.Success.ShouldBeTrue();
    }

    [Fact]
    public async Task GetFeatureFlagStatus_ShouldReturnEnabled_WhenGroupAndFlagAreActive()
    {
        repository.GetList(Arg.Any<Expression<Func<FeatureFlagStatuses, bool>>>(), Arg.Any<CancellationToken>())
            .Returns(
            [
                CreateFeatureFlagGroupStatusForProd(manualEnabled: true),
                CreateFeatureFlagAndStatusForProd(flagName: "NewUi", manualEnabled: true),
            ]);

        var result =
            await sut.GetFeatureFlagStatus(CreateGetFeatureFlagStatusRequest(), TestContext.Current.CancellationToken);

        result.FlagName.ShouldBe("NewUi");
        result.FlagEnabled.ShouldBeTrue();
        result.Success.ShouldBeTrue();
    }

    [Fact]
    public async Task GetFeatureFlagStatus_ShouldReturnDisabled_WhenFlagStatusIsMissing()
    {
        repository.GetList(Arg.Any<Expression<Func<FeatureFlagStatuses, bool>>>(), Arg.Any<CancellationToken>())
            .Returns(
            [
                CreateFeatureFlagGroupStatusForProd(manualEnabled: true),
            ]);

        var result =
            await sut.GetFeatureFlagStatus(CreateGetFeatureFlagStatusRequest(), TestContext.Current.CancellationToken);

        result.FlagName.ShouldBe("NewUi");
        result.FlagEnabled.ShouldBeFalse();
        result.Success.ShouldBeFalse();
    }

    [Fact]
    public async Task GetFeatureFlagStatus_ShouldUseScheduledStatus_WhenWindowIsActive()
    {
        repository.GetList(Arg.Any<Expression<Func<FeatureFlagStatuses, bool>>>(), Arg.Any<CancellationToken>())
            .Returns(
            [
                CreateFeatureFlagGroupStatusForProd(
                    activationType: ActivationType.Scheduled,
                    activateAfter: DateTime.UtcNow.AddMinutes(-5),
                    expireAt: DateTime.UtcNow.AddMinutes(5)),
                CreateFeatureFlagAndStatusForProd(
                    flagName: "NewUi",
                    activationType: ActivationType.Scheduled,
                    activateAfter: DateTime.UtcNow.AddMinutes(-5),
                    expireAt: DateTime.UtcNow.AddMinutes(5)),
            ]);

        var result =
            await sut.GetFeatureFlagStatus(CreateGetFeatureFlagStatusRequest(), TestContext.Current.CancellationToken);

        result.FlagName.ShouldBe("NewUi");
        result.FlagEnabled.ShouldBeTrue();
        result.Success.ShouldBeTrue();
    }

    [Fact]
    public async Task GetFeatureFlagGroupStatus_ShouldUseStatuses_WithCorrectFlagActivation()
    {
        repository.GetList(Arg.Any<Expression<Func<FeatureFlagStatuses, bool>>>(), Arg.Any<CancellationToken>())
            .Returns(
            [
                CreateFeatureFlagGroupStatusForProd(
                    activationType: ActivationType.Scheduled,
                    activateAfter: DateTime.UtcNow.AddMinutes(-5),
                    expireAt: DateTime.UtcNow.AddMinutes(5)),
                CreateFeatureFlagAndStatusForProd(
                    flagName: "flag-1-manual-within-window",
                    activationType: ActivationType.Manual,
                    manualEnabled: true),
                CreateFeatureFlagAndStatusForProd(
                    flagName: "flag-2-scheduled-within-window",
                    activationType: ActivationType.Scheduled,
                    activateAfter: DateTime.UtcNow.AddMinutes(-5)),
                CreateFeatureFlagAndStatusForProd(
                    flagName: "flag-3-manual-disabled",
                    activationType: ActivationType.Manual,
                    manualEnabled: false),
                CreateFeatureFlagAndStatusForProd(
                    flagName: "flag-4-scheduled-outside-window",
                    activationType: ActivationType.Scheduled,
                    activateAfter: DateTime.UtcNow.AddMinutes(5)),
                CreateFeatureFlagAndStatusForProd(
                    flagName: "flag-5-scheduled-within-window-expired",
                    activationType: ActivationType.Scheduled,
                    activateAfter: DateTime.UtcNow.AddMinutes(-10),
                    expireAt: DateTime.UtcNow.AddMinutes(-5)),
            ]);

        var result =
            await sut.GetFeatureFlagGroupStatus(
                CreateGetFeatureFlagGroupStatusRequest(),
                TestContext.Current.CancellationToken);

        result.GroupEnabled.ShouldBeTrue();
        result.GroupName.ShouldBe("Payments");
        result.Success.ShouldBeTrue();

        result.Features.ShouldNotBeNull();
        result.Features.Count.ShouldBe(5);

        result.Features[0].FlagName.ShouldBe("flag-1-manual-within-window");
        result.Features[0].FlagEnabled.ShouldBeTrue();

        result.Features[1].FlagName.ShouldBe("flag-2-scheduled-within-window");
        result.Features[1].FlagEnabled.ShouldBeTrue();

        result.Features[2].FlagName.ShouldBe("flag-3-manual-disabled");
        result.Features[2].FlagEnabled.ShouldBeFalse();

        result.Features[3].FlagName.ShouldBe("flag-4-scheduled-outside-window");
        result.Features[3].FlagEnabled.ShouldBeFalse();

        result.Features[4].FlagName.ShouldBe("flag-5-scheduled-within-window-expired");
        result.Features[4].FlagEnabled.ShouldBeFalse();
    }

    [Fact]
    public async Task GetFeatureFlagGroupStatus_ShouldUseEnvironmentAgnosticStatuses_WhenNoEnvironmentSpecificGroupStatus()
    {
        ReturnStatuses(
            CreateStatus(flagName: null, environmentName: null, manualEnabled: true),
            CreateStatus(flagName: "agnostic-on", environmentName: null, manualEnabled: true),
            CreateStatus(flagName: "agnostic-off", environmentName: null, manualEnabled: false));

        var result = await sut.GetFeatureFlagGroupStatus(
            CreateGetFeatureFlagGroupStatusRequest(),
            TestContext.Current.CancellationToken);

        result.Success.ShouldBeTrue();
        result.GroupEnabled.ShouldBeTrue();
        result.Features.Select(f => (f.FlagName, f.FlagEnabled)).ShouldBe(
        [
            ("agnostic-off", false),
            ("agnostic-on", true),
        ]);
    }

    [Fact]
    public async Task GetFeatureFlagStatus_ShouldFallBackToEnvironmentAgnosticFlag_WhenNoEnvironmentSpecificFlagStatus()
    {
        ReturnStatuses(
            CreateStatus(flagName: null, environmentName: "Prod", manualEnabled: true),
            CreateStatus(flagName: null, environmentName: null, manualEnabled: true),
            CreateStatus(flagName: "NewUi", environmentName: null, manualEnabled: true));

        var result =
            await sut.GetFeatureFlagStatus(CreateGetFeatureFlagStatusRequest(), TestContext.Current.CancellationToken);

        result.FlagEnabled.ShouldBeTrue();
        result.Success.ShouldBeTrue();
    }

    [Fact]
    public async Task GetFeatureFlagStatus_ShouldPreferEnvironmentSpecificFlag_OverEnvironmentAgnosticFlag()
    {
        ReturnStatuses(
            CreateStatus(flagName: null, environmentName: "Prod", manualEnabled: true),
            CreateStatus(flagName: null, environmentName: null, manualEnabled: true),
            CreateStatus(flagName: "NewUi", environmentName: "Prod", manualEnabled: false),
            CreateStatus(flagName: "NewUi", environmentName: null, manualEnabled: true));

        var result =
            await sut.GetFeatureFlagStatus(CreateGetFeatureFlagStatusRequest(), TestContext.Current.CancellationToken);

        result.FlagEnabled.ShouldBeFalse();
        result.Success.ShouldBeTrue();
    }

    [Fact]
    public async Task GetFeatureFlagStatus_ShouldReturnDisabled_WhenEnvironmentAgnosticGroupStatusIsInactive()
    {
        ReturnStatuses(
            CreateStatus(flagName: null, environmentName: "Prod", manualEnabled: true),
            CreateStatus(flagName: null, environmentName: null, manualEnabled: false),
            CreateStatus(flagName: "NewUi", environmentName: null, manualEnabled: true));

        var result =
            await sut.GetFeatureFlagStatus(CreateGetFeatureFlagStatusRequest(), TestContext.Current.CancellationToken);

        result.FlagEnabled.ShouldBeFalse();
        result.Success.ShouldBeTrue();
    }

    [Fact]
    public async Task GetFeatureFlagGroupStatus_ShouldListFlagsOnlySetForOtherEnvironments_AsDisabled()
    {
        ReturnStatuses(
            CreateStatus(flagName: null, environmentName: "Prod", manualEnabled: true),
            CreateStatus(flagName: "prod-flag", environmentName: "Prod", manualEnabled: true),
            CreateStatus(flagName: "dev-only-flag", environmentName: "Dev", manualEnabled: true));

        var result = await sut.GetFeatureFlagGroupStatus(
            CreateGetFeatureFlagGroupStatusRequest(),
            TestContext.Current.CancellationToken);

        result.Features.Select(f => (f.FlagName, f.FlagEnabled)).ShouldBe(
        [
            ("dev-only-flag", false),
            ("prod-flag", true),
        ]);
    }

    [Fact]
    public async Task GetFeatureFlagStatus_ShouldPreferRoleSpecificFlag_ForRequestedRole()
    {
        ReturnStatuses(
            CreateStatus(flagName: null, environmentName: "Prod", manualEnabled: true),
            CreateStatus(flagName: null, environmentName: "Prod", manualEnabled: true, roleName: "admin"),
            CreateStatus(flagName: "NewUi", environmentName: "Prod", manualEnabled: false),
            CreateStatus(flagName: "NewUi", environmentName: "Prod", manualEnabled: true, roleName: "admin"));

        var adminResult = await sut.GetFeatureFlagStatus(
            CreateGetFeatureFlagStatusRequest(roleName: "admin"),
            TestContext.Current.CancellationToken);
        var noRoleResult = await sut.GetFeatureFlagStatus(
            CreateGetFeatureFlagStatusRequest(),
            TestContext.Current.CancellationToken);

        adminResult.FlagEnabled.ShouldBeTrue();
        noRoleResult.FlagEnabled.ShouldBeFalse();
    }

    [Fact]
    public async Task GetFeatureFlagStatus_ShouldPreferEnvironmentRow_OverAllEnvironmentsRoleRow()
    {
        ReturnStatuses(
            CreateStatus(flagName: null, environmentName: "Prod", manualEnabled: true),
            CreateStatus(flagName: null, environmentName: null, manualEnabled: true, roleName: "admin"),
            CreateStatus(flagName: "NewUi", environmentName: "Prod", manualEnabled: false),
            CreateStatus(flagName: "NewUi", environmentName: null, manualEnabled: true, roleName: "admin"));

        var result = await sut.GetFeatureFlagStatus(
            CreateGetFeatureFlagStatusRequest(roleName: "admin"),
            TestContext.Current.CancellationToken);

        result.FlagEnabled.ShouldBeFalse();
        result.Success.ShouldBeTrue();
    }

    [Fact]
    public async Task GetFeatureFlagGroupStatus_ShouldDisableGroup_WhenGroupIsDisabledForRequestedRole()
    {
        ReturnStatuses(
            CreateStatus(flagName: null, environmentName: "Prod", manualEnabled: true),
            CreateStatus(flagName: null, environmentName: "Prod", manualEnabled: false, roleName: "viewer"),
            CreateStatus(flagName: "NewUi", environmentName: "Prod", manualEnabled: true));

        var viewerResult = await sut.GetFeatureFlagGroupStatus(
            CreateGetFeatureFlagGroupStatusRequest(roleName: "viewer"),
            TestContext.Current.CancellationToken);
        var adminResult = await sut.GetFeatureFlagGroupStatus(
            CreateGetFeatureFlagGroupStatusRequest(roleName: "admin"),
            TestContext.Current.CancellationToken);

        viewerResult.GroupEnabled.ShouldBeFalse();
        viewerResult.Features.ShouldBeEmpty();
        adminResult.GroupEnabled.ShouldBeTrue();
        adminResult.Features.Select(f => (f.FlagName, f.FlagEnabled)).ShouldBe([("NewUi", true)]);
    }

    [Fact]
    public async Task GetFeatureFlagGroupStatus_ShouldReturnUnsuccessful_WhenGroupHasNoStatuses()
    {
        ReturnStatuses();

        var result = await sut.GetFeatureFlagGroupStatus(
            CreateGetFeatureFlagGroupStatusRequest(),
            TestContext.Current.CancellationToken);

        result.GroupName.ShouldBe("Payments");
        result.GroupEnabled.ShouldBeFalse();
        result.Success.ShouldBeFalse();
        result.Features.ShouldBeEmpty();
    }

    private static FeatureFlagStatuses CreateStatus(
        string? flagName,
        string? environmentName,
        bool manualEnabled,
        string groupName = "Payments",
        string? roleName = null)
    {
        var product = new Products { Name = "LIS", Id = new Guid("747a5015-cfcd-4a89-be29-4e69406511a7") };
        var group = new FeatureGroups
        {
            Name = groupName,
            Product = product,
            ProductId = product.Id,
            Id = groupName == "Payments"
                ? new Guid("eb98d0af-b33a-408a-a586-c789b86f61f4")
                : new Guid("01b8a58d-0920-43eb-abf2-e5fd675f692f"),
        };
        var environment = environmentName is null
            ? null
            : new Environments { Name = environmentName, Id = EnvironmentId(environmentName) };

        return new FeatureFlagStatuses
        {
            ActivationType = ActivationType.Manual,
            ManualEnabled = manualEnabled,
            Group = group,
            GroupId = group.Id,
            Flag = flagName is null
                ? null
                : new FeatureFlags { Name = flagName, Group = group, GroupId = group.Id, Product = product, ProductId = product.Id },
            Environment = environment,
            EnvironmentId = environment?.Id,
            Role = roleName is null ? null : new Roles { Name = roleName },
            Product = product,
            ProductId = product.Id,
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = "tester",
        };
    }

    private static Guid EnvironmentId(string environmentName) => environmentName switch
    {
        "Prod" => new Guid("6a7cd310-0f9a-47ee-8692-69b7edbd5814"),
        _ => new Guid("429e63ac-4046-472c-8a47-5ae29a8d1024"),
    };

    private static GetFeatureFlagStatus CreateGetFeatureFlagStatusRequest(string? roleName = null)
    {
        return new GetFeatureFlagStatus
        {
            GroupName = "Payments",
            FlagName = "NewUi",
            EnvironmentName = "Prod",
            ProductName = "LIS",
            RoleName = roleName,
        };
    }

    private static GetFeatureFlagGroupStatus CreateGetFeatureFlagGroupStatusRequest(string? roleName = null)
    {
        return new GetFeatureFlagGroupStatus()
        {
            GroupName = "Payments",
            EnvironmentName = "Prod",
            ProductName = "LIS",
            RoleName = roleName,
        };
    }

    private static FeatureFlagStatuses CreateFeatureFlagGroupStatusForProd(
        ActivationType activationType = ActivationType.Manual,
        bool? manualEnabled = true,
        DateTime? activateAfter = null,
        DateTime? expireAt = null)
    {
        var product = new Products { Name = "LIS", Id = new Guid("747a5015-cfcd-4a89-be29-4e69406511a7") };
        var environment = new Environments { Name = "Prod", Id = new Guid("6a7cd310-0f9a-47ee-8692-69b7edbd5814") };
        var group = new FeatureGroups
        {
            Name = "Payments",
            Product = product,
            ProductId = product.Id,
            Id = new Guid("eb98d0af-b33a-408a-a586-c789b86f61f4"),
        };

        return new FeatureFlagStatuses
        {
            ActivationType = activationType,
            ManualEnabled = manualEnabled,
            ActivateAfter = activateAfter,
            ExpireAt = expireAt,
            Group = group,
            GroupId = group.Id,
            Flag = null,
            EnvironmentId = environment.Id,
            Environment = environment,
            Product = product,
            ProductId = product.Id,
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = "tester",
        };
    }

    private static FeatureFlagStatuses CreateFeatureFlagAndStatusForProd(
        string flagName,
        ActivationType activationType = ActivationType.Manual,
        bool? manualEnabled = true,
        DateTime? activateAfter = null,
        DateTime? expireAt = null)
    {
        var product = new Products { Name = "LIS", Id = new Guid("747a5015-cfcd-4a89-be29-4e69406511a7") };
        var environment = new Environments { Name = "Prod", Id = new Guid("6a7cd310-0f9a-47ee-8692-69b7edbd5814") };
        var group = new FeatureGroups
        {
            Name = "Payments",
            Product = product,
            ProductId = product.Id,
            Id = new Guid("eb98d0af-b33a-408a-a586-c789b86f61f4"),
        };

        return new FeatureFlagStatuses
        {
            ActivationType = activationType,
            ManualEnabled = manualEnabled,
            ActivateAfter = activateAfter,
            ExpireAt = expireAt,
            Group = group,
            GroupId = group.Id,
            Flag = new FeatureFlags
            {
                Name = flagName,
                Group = group,
                GroupId = group.Id,
                Product = product,
                ProductId = product.Id,
            },
            EnvironmentId = environment.Id,
            Environment = environment,
            Product = product,
            ProductId = product.Id,
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = "tester",
        };
    }

    private void ReturnStatuses(params FeatureFlagStatuses[] statuses) =>
        repository.GetList(Arg.Any<Expression<Func<FeatureFlagStatuses, bool>>>(), Arg.Any<CancellationToken>())
            .Returns([.. statuses]);
}
