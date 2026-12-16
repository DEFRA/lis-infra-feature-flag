// <copyright file="OpenApiMetadata.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Api.Endpoints.Public;

public static class OpenApiMetadata
{
    public static class GetRootRoute
    {
        public const string Name = "GetRoot";
        public const string Summary = "Get service operations";

        public const string Description =
            "Retrieves the service root with available operations";
    }

    public static class GetAllFeatureFlagsRoute
    {
        public const string Name = "GetAllFeatureFlags";
        public const string Summary = "Get all feature flag statuses";

        public const string Description =
            "Retrieves the feature flag statuses for all groups";
    }

    public static class GetFeatureFlagGroupStatusRoute
    {
        public const string Name = "GetFeatureFlagGroupStatus";
        public const string Summary = "Get feature flag group status";

        public const string Description =
            "Retrieves the feature flag statuses for a given group";
    }

    public static class GetFeatureFlagStatusRoute
    {
        public const string Name = "GetFeatureFlagStatus";
        public const string Summary = "Get feature flag status";

        public const string Description =
            "Retrieves the feature flag status for a given flag within a group";
    }
}
