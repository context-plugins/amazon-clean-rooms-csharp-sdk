using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record UpdateConfiguredAudienceModelAssociationOutput
{
    [JsonPropertyName("configuredAudienceModelAssociation")]
    public required ConfiguredAudienceModelAssociation ConfiguredAudienceModelAssociation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
