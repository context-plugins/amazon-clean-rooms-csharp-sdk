using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record IdMappingTableInputSourceAwsCleanRoomsServiceOperationsApi
{
    /// <summary>
    /// The unique identifier of the ID namespace association.
    /// </summary>
    [JsonPropertyName("idNamespaceAssociationId")]
    public required string IdNamespaceAssociationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the input source of the ID mapping table.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeIdMappingTableInputSource Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
