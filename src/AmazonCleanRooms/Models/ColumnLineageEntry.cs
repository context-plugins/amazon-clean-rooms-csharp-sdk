using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record ColumnLineageEntry
{
    /// <summary>
    /// The name of the column in the intermediate table.
    /// </summary>
    [JsonPropertyName("column")]
    public required string Column
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the column in the source table.
    /// </summary>
    [JsonPropertyName("sourceColumn")]
    public required string SourceColumn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the source table.
    /// </summary>
    [JsonPropertyName("sourceName")]
    public required string SourceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the source table.
    /// </summary>
    [JsonPropertyName("sourceId")]
    public required string SourceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the source table.
    /// </summary>
    [JsonPropertyName("sourceType")]
    public required SourceType SourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services account ID of the owner of the source table.
    /// </summary>
    [JsonPropertyName("sourceAccountId")]
    public required string SourceAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
