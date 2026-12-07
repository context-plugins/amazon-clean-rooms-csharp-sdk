using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record MembershipsDisallowIntermediateTableRequest
{
    /// <summary>
    /// The name of the intermediate table to disallow.
    /// </summary>
    [JsonPropertyName("intermediateTableName")]
    public required string IntermediateTableName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether to cascade the disallow action to descendant intermediate tables. Default is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeDescendants")]
    public bool? IncludeDescendants { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
