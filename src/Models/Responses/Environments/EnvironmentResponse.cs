// <copyright file="EnvironmentResponse.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Models.Responses.Environments;

using System.Text.Json.Serialization;

public class EnvironmentResponse
{
    public required Guid Id { get; set; }

    public required string Name { get; set; }

    public string? Description { get; set; }

    [JsonPropertyName("_links")]
    public required EnvironmentLinks Links { get; set; }
}
