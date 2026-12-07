using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record IdMappingConfig
{
    /// <summary>
    /// An indicator as to whether you can use your column as a dimension column in the ID mapping table (TRUE) or not (FALSE). Default is FALSE.
    /// </summary>
    [JsonPropertyName("allowUseAsDimensionColumn")]
    public required bool AllowUseAsDimensionColumn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
