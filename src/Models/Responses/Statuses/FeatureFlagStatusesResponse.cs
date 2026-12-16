// <copyright file="FeatureFlagStatusesResponse.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Models.Responses.Statuses;

using System.Text.Json.Serialization;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Products;

public class FeatureFlagStatusesResponse
{
    public List<FeatureFlagStatusResponse> Statuses { get; set; } = [];

    [JsonPropertyName("_links")]
    public required CollectionLinks Links { get; set; }
}
