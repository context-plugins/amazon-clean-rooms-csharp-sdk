using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record AnalysisRuleAggregation
{
    /// <summary>
    /// The columns that query runners are allowed to use in aggregation queries.
    /// </summary>
    [JsonPropertyName("aggregateColumns")]
    public required IReadOnlyList<AggregateColumn> AggregateColumns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Columns in configured table that can be used in join statements and/or as aggregate columns. They can never be outputted directly.
    /// </summary>
    [JsonPropertyName("joinColumns")]
    public required IReadOnlyList<string> JoinColumns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Control that requires member who runs query to do a join with their configured table and/or other configured table in query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("joinRequired")]
    public string? JoinRequired { get; init; }

    /// <summary>
    /// Which logical operators (if any) are to be used in an INNER JOIN match condition. Default is AND.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedJoinOperators")]
    public IReadOnlyList<string>? AllowedJoinOperators { get; init; }

    /// <summary>
    /// The columns that query runners are allowed to select, group by, or filter by.
    /// </summary>
    [JsonPropertyName("dimensionColumns")]
    public required IReadOnlyList<string> DimensionColumns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Set of scalar functions that are allowed to be used on dimension columns and the output of aggregation of metrics.
    /// </summary>
    [JsonPropertyName("scalarFunctions")]
    public required IReadOnlyList<string> ScalarFunctions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Columns that must meet a specific threshold value (after an aggregation function is applied to it) for each output row to be returned.
    /// </summary>
    [JsonPropertyName("outputConstraints")]
    public required IReadOnlyList<AggregationConstraint> OutputConstraints
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An indicator as to whether additional analyses (such as Clean Rooms ML) can be applied to the output of the direct query. The additionalAnalyses parameter is currently supported for the list analysis rule (AnalysisRuleList) and the custom analysis rule (AnalysisRuleCustom).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalAnalyses")]
    public AdditionalAnalysesAnalysisRuleAggregation? AdditionalAnalyses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AnalysisRuleAggregation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AggregateColumns.ValueEquals(other.AggregateColumns)
            && JoinColumns.ValueEquals(other.JoinColumns)
            && JoinRequired.ValueEquals(other.JoinRequired)
            && AllowedJoinOperators.ValueEquals(other.AllowedJoinOperators)
            && DimensionColumns.ValueEquals(other.DimensionColumns)
            && ScalarFunctions.ValueEquals(other.ScalarFunctions)
            && OutputConstraints.ValueEquals(other.OutputConstraints)
            && AdditionalAnalyses.ValueEquals(other.AdditionalAnalyses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AggregateColumns);
        hash.AddValue(JoinColumns);
        hash.AddValue(JoinRequired);
        hash.AddValue(AllowedJoinOperators);
        hash.AddValue(DimensionColumns);
        hash.AddValue(ScalarFunctions);
        hash.AddValue(OutputConstraints);
        hash.AddValue(AdditionalAnalyses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
