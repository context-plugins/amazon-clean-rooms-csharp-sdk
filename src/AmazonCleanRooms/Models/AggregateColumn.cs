using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record AggregateColumn
{
    /// <summary>
    /// Column names in configured table of aggregate columns.
    /// </summary>
    [JsonPropertyName("columnNames")]
    public required IReadOnlyList<string> ColumnNames
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Aggregation function that can be applied to aggregate column in query.
    /// </summary>
    [JsonPropertyName("function")]
    public required string Function
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AggregateColumn? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ColumnNames.ValueEquals(other.ColumnNames)
            && Function.ValueEquals(other.Function)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ColumnNames);
        hash.AddValue(Function);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
