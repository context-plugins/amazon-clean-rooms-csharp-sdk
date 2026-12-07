using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record AggregationConstraint
{
    /// <summary>
    /// Column in aggregation constraint for which there must be a minimum number of distinct values in an output row for it to be in the query output.
    /// </summary>
    [JsonPropertyName("columnName")]
    public required string ColumnName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The minimum number of distinct values that an output row must be an aggregation of. Minimum threshold of distinct values for a specified column that must exist in an output row for it to be in the query output.
    /// </summary>
    [JsonPropertyName("minimum")]
    public required int Minimum { get; init; }

    /// <summary>
    /// The type of aggregation the constraint allows. The only valid value is currently <c>COUNT_DISTINCT</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
