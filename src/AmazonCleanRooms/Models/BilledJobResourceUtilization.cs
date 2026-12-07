using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record BilledJobResourceUtilization
{
    /// <summary>
    /// The number of Clean Rooms Processing Unit (CRPU) hours that have been billed.
    /// </summary>
    [JsonPropertyName("units")]
    public required double Units { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
