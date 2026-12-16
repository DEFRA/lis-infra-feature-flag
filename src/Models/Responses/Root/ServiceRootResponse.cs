// <copyright file="ServiceRootResponse.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Models.Responses.Root;

using System.Text.Json.Serialization;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Products;

public class ServiceRootResponse
{
    public required string Name { get; set; }

    public List<ServiceOperationResponse> Operations { get; set; } = [];

    [JsonPropertyName("_links")]
    public required CollectionLinks Links { get; set; }
}
