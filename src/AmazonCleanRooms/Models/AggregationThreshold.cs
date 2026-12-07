using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record AggregationThreshold
{
    /// <summary>
    /// The identity column, such as user_id, whose distinct values Clean Rooms counts to enforce minimum aggregation thresholds. Currently, you can specify only one column, and its data type must be string, varchar, or char.
    /// </summary>
    [JsonPropertyName("identityColumns")]
    public required IReadOnlyList<string> IdentityColumns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The minimum number of distinct identities that each query output group must represent. This threshold applies to all output columns in the table. To override this threshold for a specific column, use outputColumnThresholds.
    /// </summary>
    [JsonPropertyName("minimumIdentityCount")]
    public required int MinimumIdentityCount { get; init; }

    /// <summary>
    /// The type of aggregation that the threshold enforces. Currently, the only supported value is COUNT_DISTINCT, which counts the distinct values in the identity column.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "COUNT_DISTINCT";

    /// <summary>
    /// The per-column overrides of minimumIdentityCount. An output column without an override uses minimumIdentityCount.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputColumnThresholds")]
    public IReadOnlyList<OutputColumnThreshold>? OutputColumnThresholds { get; init; }

    /// <summary>
    /// Specifies whether a query can aggregate a transformed column. This applies to the arguments of both aggregate and window functions. Valid values are: COLUMNS_ONLY – A query can aggregate only a direct column reference, such as SUM(amount), or a constant. Clean Rooms rejects a query that transforms a column and then aggregates it, such as SUM(amount * 2) or SUM(ROUND(amount)). ANY_EXPRESSION – A query can aggregate any expression. This includes arithmetic, such as SUM(price * quantity); a cast, such as SUM(CAST(amount AS DECIMAL)); a nested function call, such as SUM(COALESCE(amount, 0)); and a
    /// </summary>
    [JsonPropertyName("allowedAggregateExpressionType")]
    public required AllowedAggregateExpressionType AllowedAggregateExpressionType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AggregationThreshold? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IdentityColumns.ValueEquals(other.IdentityColumns)
            && MinimumIdentityCount.ValueEquals(other.MinimumIdentityCount)
            && Type.ValueEquals(other.Type)
            && OutputColumnThresholds.ValueEquals(other.OutputColumnThresholds)
            && AllowedAggregateExpressionType.ValueEquals(other.AllowedAggregateExpressionType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IdentityColumns);
        hash.AddValue(MinimumIdentityCount);
        hash.AddValue(Type);
        hash.AddValue(OutputColumnThresholds);
        hash.AddValue(AllowedAggregateExpressionType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
