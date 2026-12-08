// <copyright file="ProductsResponse.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Models.Responses.Products;

using System.Text.Json.Serialization;

public class ProductsResponse
{
    public List<ProductResponse> Products { get; set; } = [];

    [JsonPropertyName("_links")]
    public required CollectionLinks Links { get; set; }
}
