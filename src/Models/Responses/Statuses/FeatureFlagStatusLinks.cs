// <copyright file="FeatureFlagStatusLinks.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Models.Responses.Statuses;

using System.Text.Json.Serialization;
using Defra.Livestock.Infra.FeatureFlag.Models.Responses.Products;

public class FeatureFlagStatusLinks
{
    public required LinkResource Self { get; set; }

    public required LinkResource Product { get; set; }

    public required LinkResource Group { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public LinkResource? Flag { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public LinkResource? Environment { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public LinkResource? Role { get; set; }
}
