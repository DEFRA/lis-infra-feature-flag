// <copyright file="RolesResponse.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Models.Responses.Roles;

using System.Text.Json.Serialization;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Products;

public class RolesResponse
{
    public List<RoleResponse> Roles { get; set; } = [];

    [JsonPropertyName("_links")]
    public required CollectionLinks Links { get; set; }
}
