using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record ProtectedQueryResult
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("output")]
    public required ProtectedQueryOutput Output
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
