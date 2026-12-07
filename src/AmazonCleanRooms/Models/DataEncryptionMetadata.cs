using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record DataEncryptionMetadata
{
    /// <summary>
    /// Indicates whether encrypted tables can contain cleartext data (TRUE) or are to cryptographically process every column (FALSE).
    /// </summary>
    [JsonPropertyName("allowCleartext")]
    public required bool AllowCleartext { get; init; }

    /// <summary>
    /// Indicates whether Fingerprint columns can contain duplicate entries (TRUE) or are to contain only non-repeated values (FALSE).
    /// </summary>
    [JsonPropertyName("allowDuplicates")]
    public required bool AllowDuplicates { get; init; }

    /// <summary>
    /// Indicates whether Fingerprint columns can be joined on any other Fingerprint column with a different name (TRUE) or can only be joined on Fingerprint columns of the same name (FALSE).
    /// </summary>
    [JsonPropertyName("allowJoinsOnColumnsWithDifferentNames")]
    public required bool AllowJoinsOnColumnsWithDifferentNames { get; init; }

    /// <summary>
    /// Indicates whether NULL values are to be copied as NULL to encrypted tables (TRUE) or cryptographically processed (FALSE).
    /// </summary>
    [JsonPropertyName("preserveNulls")]
    public required bool PreserveNulls { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
