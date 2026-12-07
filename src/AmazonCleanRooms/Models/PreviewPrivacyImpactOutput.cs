using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record PreviewPrivacyImpactOutput
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("privacyImpact")]
    public required PrivacyImpact PrivacyImpact
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
