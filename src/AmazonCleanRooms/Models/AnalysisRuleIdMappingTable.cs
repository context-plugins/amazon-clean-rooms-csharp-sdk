using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record AnalysisRuleIdMappingTable
{
    /// <summary>
    /// The columns that query runners are allowed to use in an INNER JOIN statement.
    /// </summary>
    [JsonPropertyName("joinColumns")]
    public required IReadOnlyList<string> JoinColumns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The query constraints of the analysis rule ID mapping table.
    /// </summary>
    [JsonPropertyName("queryConstraints")]
    public required IReadOnlyList<QueryConstraint> QueryConstraints
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The columns that query runners are allowed to select, group by, or filter by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dimensionColumns")]
    public IReadOnlyList<string>? DimensionColumns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AnalysisRuleIdMappingTable? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JoinColumns.ValueEquals(other.JoinColumns)
            && QueryConstraints.ValueEquals(other.QueryConstraints)
            && DimensionColumns.ValueEquals(other.DimensionColumns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JoinColumns);
        hash.AddValue(QueryConstraints);
        hash.AddValue(DimensionColumns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
