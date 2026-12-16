// <copyright file="ResourceServiceTests.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Services.Tests;

using System.Linq.Expressions;
using System.Text.Json;
using Defra.Livestock.Infra.FeatureFlag.Database.Domain;
using Defra.Livestock.Infra.FeatureFlag.Database.Entities;
using Defra.Livestock.Infra.FeatureFlag.Repositories.Environments;
using Defra.Livestock.Infra.FeatureFlag.Repositories.FeatureFlags;
using Defra.Livestock.Infra.FeatureFlag.Repositories.FeatureFlagStatuses;
using Defra.Livestock.Infra.FeatureFlag.Repositories.FeatureGroups;
using Defra.Livestock.Infra.FeatureFlag.Repositories.Products;
using Defra.Livestock.Infra.FeatureFlag.Repositories.Roles;
using NSubstitute;

public class ResourceServiceTests
{
    private static readonly Guid ProductId = Guid.NewGuid();
    private static readonly Guid GroupId = Guid.NewGuid();

    private readonly IProductRepository productRepository = Substitute.For<IProductRepository>();
    private readonly IRoleRepository roleRepository = Substitute.For<IRoleRepository>();
    private readonly IEnvironmentRepository environmentRepository = Substitute.For<IEnvironmentRepository>();
    private readonly IFeatureGroupRepository groupRepository = Substitute.For<IFeatureGroupRepository>();
    private readonly IFeatureFlagRepository flagRepository = Substitute.For<IFeatureFlagRepository>();
    private readonly IFeatureFlagStatusRepository statusRepository = Substitute.For<IFeatureFlagStatusRepository>();
    private readonly ResourceService sut;

    public ResourceServiceTests()
    {
        sut = new ResourceService(
            productRepository,
            roleRepository,
            environmentRepository,
            groupRepository,
            flagRepository,
            statusRepository);
    }

    [Fact]
    public async Task GetProducts_ShouldMapProductsWithLinks()
    {
        productRepository.GetAll(Arg.Any<CancellationToken>())
            .Returns([new Products { Id = ProductId, Name = "LIS", Description = "Livestock Information System" }]);

        var result = await sut.GetProducts(TestContext.Current.CancellationToken);

        var product = result.Products.ShouldHaveSingleItem();
        product.Id.ShouldBe(ProductId);
        product.Name.ShouldBe("LIS");
        product.Description.ShouldBe("Livestock Information System");
        product.Links.Self.Href.ShouldBe($"/product/{ProductId:D}");
        result.Links.Self.Href.ShouldBe("/product");
    }

    [Fact]
    public async Task GetRoles_ShouldMapRolesWithLinks()
    {
        var roleId = Guid.NewGuid();
        roleRepository.GetAll(Arg.Any<CancellationToken>())
            .Returns([new Roles { Id = roleId, Name = "keeper", Description = "Livestock keepers" }]);

        var result = await sut.GetRoles(TestContext.Current.CancellationToken);

        var role = result.Roles.ShouldHaveSingleItem();
        role.Name.ShouldBe("keeper");
        role.Description.ShouldBe("Livestock keepers");
        role.Links.Self.Href.ShouldBe($"/role/{roleId:D}");
        result.Links.Self.Href.ShouldBe("/role");
    }

    [Fact]
    public async Task GetEnvironments_ShouldMapEnvironmentsWithLinks()
    {
        var environmentId = Guid.NewGuid();
        environmentRepository.GetAll(Arg.Any<CancellationToken>())
            .Returns([new Environments { Id = environmentId, Name = "dev" }]);

        var result = await sut.GetEnvironments(TestContext.Current.CancellationToken);

        var environment = result.Environments.ShouldHaveSingleItem();
        environment.Name.ShouldBe("dev");
        environment.Links.Self.Href.ShouldBe($"/environment/{environmentId:D}");
        result.Links.Self.Href.ShouldBe("/environment");
    }

    [Fact]
    public async Task GetGroups_ShouldMapGroupsWithProductLink()
    {
        groupRepository.GetAll(Arg.Any<CancellationToken>())
            .Returns([new FeatureGroups { Id = GroupId, Name = "Cattle_Register", ProductId = ProductId }]);

        var result = await sut.GetGroups(TestContext.Current.CancellationToken);

        var group = result.Groups.ShouldHaveSingleItem();
        group.ProductId.ShouldBe(ProductId);
        group.Links.Self.Href.ShouldBe($"/group/{GroupId:D}");
        group.Links.Product!.Href.ShouldBe($"/product/{ProductId:D}");
        result.Links.Self.Href.ShouldBe("/group");
    }

    [Fact]
    public async Task GetFlags_ShouldMapFlagsWithProductAndGroupLinks()
    {
        var flagId = Guid.NewGuid();
        flagRepository.GetAll(Arg.Any<CancellationToken>())
            .Returns([new FeatureFlags { Id = flagId, Name = "basic_details", ProductId = ProductId, GroupId = GroupId }]);

        var result = await sut.GetFlags(TestContext.Current.CancellationToken);

        var flag = result.Flags.ShouldHaveSingleItem();
        flag.ProductId.ShouldBe(ProductId);
        flag.GroupId.ShouldBe(GroupId);
        flag.Links.Self.Href.ShouldBe($"/flag/{flagId:D}");
        flag.Links.Product!.Href.ShouldBe($"/product/{ProductId:D}");
        flag.Links.Group!.Href.ShouldBe($"/group/{GroupId:D}");
        result.Links.Self.Href.ShouldBe("/flag");
    }

    [Fact]
    public async Task GetFlag_ShouldLeaveOutLinks_WhenProductAndGroupAreNotSet()
    {
        var flagId = Guid.NewGuid();
        flagRepository.GetById(flagId, Arg.Any<CancellationToken>())
            .Returns(new FeatureFlags { Id = flagId, Name = "orphan" });

        var result = await sut.GetFlag(flagId, TestContext.Current.CancellationToken);

        result.ShouldNotBeNull();
        var links = JsonSerializer.SerializeToElement(result.Links);
        links.TryGetProperty(nameof(result.Links.Product), out _).ShouldBeFalse();
        links.TryGetProperty(nameof(result.Links.Group), out _).ShouldBeFalse();
    }

    [Fact]
    public async Task GetStatuses_ShouldMapStatusesWithLinks_OrderedByGroupFlagEnvironmentAndRole()
    {
        var roleId = Guid.NewGuid();
        var paymentsFlagForRole = CreateStatus("Payments", flagName: "new_ui", roleId: roleId);
        var paymentsGroup = CreateStatus("Payments");
        var adminFlag = CreateStatus("Admin", flagName: "audit");
        statusRepository.GetList(Arg.Any<Expression<Func<FeatureFlagStatuses, bool>>>(), Arg.Any<CancellationToken>())
            .Returns([paymentsFlagForRole, paymentsGroup, adminFlag]);

        var result = await sut.GetStatuses(TestContext.Current.CancellationToken);

        result.Statuses.Select(status => status.Id).ShouldBe([adminFlag.Id, paymentsGroup.Id, paymentsFlagForRole.Id]);
        result.Links.Self.Href.ShouldBe("/status");

        var roleRow = result.Statuses[2];
        roleRow.ActivationType.ShouldBe("manual");
        roleRow.ManualEnabled.ShouldBe(true);
        roleRow.UpdatedBy.ShouldBe("tester");
        roleRow.Links.Self.Href.ShouldBe($"/status/{roleRow.Id:D}");
        roleRow.Links.Product.Href.ShouldBe($"/product/{ProductId:D}");
        roleRow.Links.Group.Href.ShouldBe($"/group/{roleRow.GroupId:D}");
        roleRow.Links.Flag!.Href.ShouldBe($"/flag/{roleRow.FlagId:D}");
        roleRow.Links.Role!.Href.ShouldBe($"/role/{roleId:D}");
        roleRow.Links.Environment.ShouldBeNull();
    }

    [Fact]
    public async Task GetStatus_ShouldMapScheduledStatus_WhenFound()
    {
        var status = CreateStatus("Payments");
        status.ActivationType = ActivationType.Scheduled;
        status.ManualEnabled = null;
        status.ActivateAfter = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        statusRepository.GetList(Arg.Any<Expression<Func<FeatureFlagStatuses, bool>>>(), Arg.Any<CancellationToken>())
            .Returns([status]);

        var result = await sut.GetStatus(status.Id, TestContext.Current.CancellationToken);

        result.ShouldNotBeNull();
        result.ActivationType.ShouldBe("scheduled");
        result.ActivateAfter.ShouldBe(status.ActivateAfter);
        result.Links.Flag.ShouldBeNull();
    }

    [Fact]
    public async Task GetById_ShouldReturnNull_WhenNotFound()
    {
        statusRepository.GetList(Arg.Any<Expression<Func<FeatureFlagStatuses, bool>>>(), Arg.Any<CancellationToken>())
            .Returns([]);
        var id = Guid.NewGuid();
        var cancellationToken = TestContext.Current.CancellationToken;

        (await sut.GetProduct(id, cancellationToken)).ShouldBeNull();
        (await sut.GetRole(id, cancellationToken)).ShouldBeNull();
        (await sut.GetEnvironment(id, cancellationToken)).ShouldBeNull();
        (await sut.GetGroup(id, cancellationToken)).ShouldBeNull();
        (await sut.GetFlag(id, cancellationToken)).ShouldBeNull();
        (await sut.GetStatus(id, cancellationToken)).ShouldBeNull();
    }

    [Fact]
    public async Task GetById_ShouldMapEntity_WhenFound()
    {
        var id = Guid.NewGuid();
        var cancellationToken = TestContext.Current.CancellationToken;
        productRepository.GetById(id, Arg.Any<CancellationToken>()).Returns(new Products { Id = id, Name = "LIS" });
        roleRepository.GetById(id, Arg.Any<CancellationToken>()).Returns(new Roles { Id = id, Name = "keeper" });
        environmentRepository.GetById(id, Arg.Any<CancellationToken>()).Returns(new Environments { Id = id, Name = "dev" });
        groupRepository.GetById(id, Arg.Any<CancellationToken>()).Returns(new FeatureGroups { Id = id, Name = "Cattle_Register" });

        (await sut.GetProduct(id, cancellationToken))!.Links.Self.Href.ShouldBe($"/product/{id:D}");
        (await sut.GetRole(id, cancellationToken))!.Links.Self.Href.ShouldBe($"/role/{id:D}");
        (await sut.GetEnvironment(id, cancellationToken))!.Links.Self.Href.ShouldBe($"/environment/{id:D}");
        (await sut.GetGroup(id, cancellationToken))!.Links.Product.ShouldBeNull();
    }

    private static FeatureFlagStatuses CreateStatus(string groupName, string? flagName = null, Guid? roleId = null)
    {
        var group = new FeatureGroups { Id = Guid.NewGuid(), Name = groupName, ProductId = ProductId };

        return new FeatureFlagStatuses
        {
            Id = Guid.NewGuid(),
            ProductId = ProductId,
            GroupId = group.Id,
            Group = group,
            FlagId = flagName is null ? null : Guid.NewGuid(),
            Flag = flagName is null ? null : new FeatureFlags { Name = flagName },
            RoleId = roleId,
            Role = roleId is null ? null : new Roles { Id = roleId.Value, Name = "keeper" },
            ActivationType = ActivationType.Manual,
            ManualEnabled = true,
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = "tester",
        };
    }
}
