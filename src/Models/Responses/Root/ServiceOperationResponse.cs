// <copyright file="ServiceOperationResponse.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Models.Responses.Root;

public class ServiceOperationResponse
{
    public required string Name { get; set; }

    public required string Method { get; set; }

    public required string Href { get; set; }

    public required string Description { get; set; }
}
