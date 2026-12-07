using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record PopulateIdMappingTableOutput
{
    /// <summary>
    /// The unique identifier of the mapping job that will populate the ID mapping table.
    /// </summary>
    [JsonPropertyName("idMappingJobId")]
    public required string IdMappingJobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
