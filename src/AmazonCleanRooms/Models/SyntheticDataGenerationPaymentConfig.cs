using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record SyntheticDataGenerationPaymentConfig
{
    /// <summary>
    /// Indicates who is responsible for paying for synthetic data generation.
    /// </summary>
    [JsonPropertyName("isResponsible")]
    public required bool IsResponsible { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
