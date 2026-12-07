using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record PreviewPrivacyImpactParametersInput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("differentialPrivacy")]
    public DifferentialPrivacyPreviewParametersInput? DifferentialPrivacy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
