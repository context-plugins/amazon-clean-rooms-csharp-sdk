using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record IdNamespaceAssociationInputReferencePropertiesSummary
{
    /// <summary>
    /// The ID namespace type for this ID namespace association.
    /// </summary>
    [JsonPropertyName("idNamespaceType")]
    public required IdNamespaceType IdNamespaceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
