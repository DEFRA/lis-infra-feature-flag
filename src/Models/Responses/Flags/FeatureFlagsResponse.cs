// <copyright file="FeatureFlagsResponse.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Models.Responses.Flags;

using System.Text.Json.Serialization;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Products;

public class FeatureFlagsResponse
{
    public List<FeatureFlagResponse> Flags { get; set; } = [];

    [JsonPropertyName("_links")]
    public required CollectionLinks Links { get; set; }
}
