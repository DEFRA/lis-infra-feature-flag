// <copyright file="FeatureFlagStatusResponse.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Models.Responses.Statuses;

using System.Text.Json.Serialization;

public class FeatureFlagStatusResponse
{
    public required Guid Id { get; set; }

    public required Guid ProductId { get; set; }

    public required Guid GroupId { get; set; }

    /// <summary>
    /// Gets or sets the flag id. Null means the row is the status for the whole group.
    /// </summary>
    public Guid? FlagId { get; set; }

    /// <summary>
    /// Gets or sets the environment id. Null means all environments.
    /// </summary>
    public Guid? EnvironmentId { get; set; }

    /// <summary>
    /// Gets or sets the role id. Null means all roles.
    /// </summary>
    public Guid? RoleId { get; set; }

    public required string ActivationType { get; set; }

    public bool? ManualEnabled { get; set; }

    public DateTime? ActivateAfter { get; set; }

    public DateTime? ExpireAt { get; set; }

    public required DateTime UpdatedAt { get; set; }

    public required string UpdatedBy { get; set; }

    [JsonPropertyName("_links")]
    public required FeatureFlagStatusLinks Links { get; set; }
}
