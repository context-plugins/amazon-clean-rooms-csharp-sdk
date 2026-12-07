using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record ConsolidatedPolicyAggregation
{
    /// <summary>
    /// Aggregate columns in consolidated policy aggregation.
    /// </summary>
    [JsonPropertyName("aggregateColumns")]
    public required IReadOnlyList<AggregateColumn> AggregateColumns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The columns to join on.
    /// </summary>
    [JsonPropertyName("joinColumns")]
    public required IReadOnlyList<string> JoinColumns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Join required
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("joinRequired")]
    public string? JoinRequired { get; init; }

    /// <summary>
    /// The allowed join operators.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedJoinOperators")]
    public IReadOnlyList<string>? AllowedJoinOperators { get; init; }

    /// <summary>
    /// The dimension columns of the consolidated policy aggregation.
    /// </summary>
    [JsonPropertyName("dimensionColumns")]
    public required IReadOnlyList<string> DimensionColumns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The scalar functions.
    /// </summary>
    [JsonPropertyName("scalarFunctions")]
    public required IReadOnlyList<string> ScalarFunctions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The output constraints of the consolidated policy aggregation.
    /// </summary>
    [JsonPropertyName("outputConstraints")]
    public required IReadOnlyList<AggregationConstraint> OutputConstraints
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Additional analyses for the consolidated policy aggregation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalAnalyses")]
    public AdditionalAnalysesConsolidatedPolicyAggregation? AdditionalAnalyses { get; init; }

    /// <summary>
    /// The allowed result receivers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedResultReceivers")]
    public IReadOnlyList<string>? AllowedResultReceivers { get; init; }

    /// <summary>
    /// The additional analyses allowed by the consolidated policy aggregation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedAdditionalAnalyses")]
    public IReadOnlyList<string>? AllowedAdditionalAnalyses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConsolidatedPolicyAggregation? other)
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
            && AllowedResultReceivers.ValueEquals(other.AllowedResultReceivers)
            && AllowedAdditionalAnalyses.ValueEquals(other.AllowedAdditionalAnalyses)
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
        hash.AddValue(AllowedResultReceivers);
        hash.AddValue(AllowedAdditionalAnalyses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
