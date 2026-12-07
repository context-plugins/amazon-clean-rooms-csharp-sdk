using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record DifferentialPrivacySensitivityParameters
{
    /// <summary>
    /// The type of aggregation function that was run.
    /// </summary>
    [JsonPropertyName("aggregationType")]
    public required AggregationType AggregationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The aggregation expression that was run.
    /// </summary>
    [JsonPropertyName("aggregationExpression")]
    public required string AggregationExpression
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum number of rows contributed by a user in a SQL query.
    /// </summary>
    [JsonPropertyName("userContributionLimit")]
    public required int UserContributionLimit { get; init; }

    /// <summary>
    /// The lower bound of the aggregation expression.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minColumnValue")]
    public double? MinColumnValue { get; init; }

    /// <summary>
    /// The upper bound of the aggregation expression.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxColumnValue")]
    public double? MaxColumnValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
