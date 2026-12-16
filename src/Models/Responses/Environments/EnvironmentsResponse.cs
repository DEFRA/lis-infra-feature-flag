// <copyright file="EnvironmentsResponse.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Models.Responses.Environments;

using System.Text.Json.Serialization;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Products;

public class EnvironmentsResponse
{
    public List<EnvironmentResponse> Environments { get; set; } = [];

    [JsonPropertyName("_links")]
    public required CollectionLinks Links { get; set; }
}
