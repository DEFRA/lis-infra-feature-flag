// <copyright file="FeatureFlagResponse.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Models.Responses.Flags;

using System.Text.Json.Serialization;

public class FeatureFlagResponse
{
    public required Guid Id { get; set; }

    public required string Name { get; set; }

    public string? Description { get; set; }

    public Guid? ProductId { get; set; }

    public Guid? GroupId { get; set; }

    [JsonPropertyName("_links")]
    public required FeatureFlagLinks Links { get; set; }
}
