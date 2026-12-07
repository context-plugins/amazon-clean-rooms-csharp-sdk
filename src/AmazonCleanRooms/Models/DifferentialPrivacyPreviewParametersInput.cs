using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record DifferentialPrivacyPreviewParametersInput
{
    /// <summary>
    /// The epsilon value that you want to preview.
    /// </summary>
    [JsonPropertyName("epsilon")]
    public required int Epsilon { get; init; }

    /// <summary>
    /// Noise added per query is measured in terms of the number of users whose contributions you want to obscure. This value governs the rate at which the privacy budget is depleted.
    /// </summary>
    [JsonPropertyName("usersNoisePerQuery")]
    public required int UsersNoisePerQuery { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
