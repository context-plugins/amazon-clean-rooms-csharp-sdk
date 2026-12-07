using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record IntermediateTableSchemaTypeProperties
{
    /// <summary>
    /// The unique identifier of the intermediate table.
    /// </summary>
    [JsonPropertyName("intermediateTableId")]
    public required string IntermediateTableId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
