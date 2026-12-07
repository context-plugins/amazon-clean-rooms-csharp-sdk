using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record ProtectedJobReceiverConfiguration
{
    /// <summary>
    /// The analysis type for the protected job receiver configuration.
    /// </summary>
    [JsonPropertyName("analysisType")]
    public string AnalysisType { get; } = "DIRECT_ANALYSIS";

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configurationDetails")]
    public ProtectedJobConfigurationDetails? ConfigurationDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
