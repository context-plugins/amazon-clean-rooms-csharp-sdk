using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record ConfiguredTableAssociationSchemaTypeProperties
{
    /// <summary>
    /// The unique identifier of the configured table association.
    /// </summary>
    [JsonPropertyName("configuredTableAssociationId")]
    public required string ConfiguredTableAssociationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
