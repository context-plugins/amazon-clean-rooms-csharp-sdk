using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record ProtectedJobResultConfigurationInput
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("outputConfiguration")]
    public required ProtectedJobOutputConfigurationInput OutputConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
