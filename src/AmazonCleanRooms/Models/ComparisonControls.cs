using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record ComparisonControls
{
    /// <summary>
    /// The columns that a query can compare to literal values, for example, in a WHERE clause. Clean Rooms rejects a query that compares any other column to a literal value. Specify an empty list to block literal comparison on every column. You can't specify a column that you also use as an identity column in an aggregation threshold.
    /// </summary>
    [JsonPropertyName("allowedLiteralComparisonColumns")]
    public required IReadOnlyList<string> AllowedLiteralComparisonColumns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The columns that a query can compare to another column, for example, in a join, a WHERE clause, a GROUP BY clause, or a window function. Clean Rooms rejects a query that uses any other column in a column-to-column comparison. Specify an empty list to block column-to-column comparison on every column.
    /// </summary>
    [JsonPropertyName("allowedColumnComparisonColumns")]
    public required IReadOnlyList<string> AllowedColumnComparisonColumns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ComparisonControls? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AllowedLiteralComparisonColumns.ValueEquals(other.AllowedLiteralComparisonColumns)
            && AllowedColumnComparisonColumns.ValueEquals(other.AllowedColumnComparisonColumns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AllowedLiteralComparisonColumns);
        hash.AddValue(AllowedColumnComparisonColumns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
