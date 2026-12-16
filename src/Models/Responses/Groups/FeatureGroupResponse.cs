// <copyright file="FeatureGroupResponse.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Models.Responses.Groups;

using System.Text.Json.Serialization;

public class FeatureGroupResponse
{
    public required Guid Id { get; set; }

    public required string Name { get; set; }

    public string? Description { get; set; }

    public Guid? ProductId { get; set; }

    [JsonPropertyName("_links")]
    public required FeatureGroupLinks Links { get; set; }
}
