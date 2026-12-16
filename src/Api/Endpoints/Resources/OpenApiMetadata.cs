// <copyright file="OpenApiMetadata.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Api.Endpoints.Resources;

public static class OpenApiMetadata
{
    public static readonly EndpointDescription GetProducts = new("GetProducts", "Get products", "Retrieves all products");
    public static readonly EndpointDescription GetProduct = new("GetProduct", "Get product", "Retrieves a product by id");
    public static readonly EndpointDescription GetRoles = new("GetRoles", "Get roles", "Retrieves all roles");
    public static readonly EndpointDescription GetRole = new("GetRole", "Get role", "Retrieves a role by id");
    public static readonly EndpointDescription GetEnvironments = new("GetEnvironments", "Get environments", "Retrieves all environments");
    public static readonly EndpointDescription GetEnvironment = new("GetEnvironment", "Get environment", "Retrieves an environment by id");
    public static readonly EndpointDescription GetGroups = new("GetGroups", "Get feature groups", "Retrieves all feature groups");
    public static readonly EndpointDescription GetGroup = new("GetGroup", "Get feature group", "Retrieves a feature group by id");
    public static readonly EndpointDescription GetFlags = new("GetFlags", "Get feature flags", "Retrieves all feature flags");
    public static readonly EndpointDescription GetFlag = new("GetFlag", "Get feature flag", "Retrieves a feature flag by id");

    public static readonly EndpointDescription GetStatuses =
        new("GetStatuses", "Get feature flag statuses", "Retrieves all stored feature flag status rows, without evaluating them");

    public static readonly EndpointDescription GetStatus =
        new("GetStatus", "Get feature flag status row", "Retrieves a stored feature flag status row by id, without evaluating it");

    public sealed record EndpointDescription(string Name, string Summary, string Description);
}
