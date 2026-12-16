// <copyright file="ProductResponse.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Models.Responses.Products;

using System.Text.Json.Serialization;

public class ProductResponse
{
    public required Guid Id { get; set; }

    public required string Name { get; set; }

    public string? Description { get; set; }

    [JsonPropertyName("_links")]
    public required ProductLinks Links { get; set; }
}
