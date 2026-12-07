using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record InheritedDisallowedOutputColumns
{
    /// <summary>
    /// The list of column names that are disallowed from appearing in query output, inherited from parent tables.
    /// </summary>
    [JsonPropertyName("value")]
    public required IReadOnlyList<string> Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The lineage information that traces each disallowed output column back to its source in a parent table.
    /// </summary>
    [JsonPropertyName("columnLineage")]
    public required IReadOnlyList<ColumnLineageEntry> ColumnLineage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InheritedDisallowedOutputColumns? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Value.ValueEquals(other.Value)
            && ColumnLineage.ValueEquals(other.ColumnLineage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Value);
        hash.AddValue(ColumnLineage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
