using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record InheritedAllowedResultReceivers
{
    /// <summary>
    /// The effective list of Amazon Web Services account IDs allowed to receive results, inherited from parent tables.
    /// </summary>
    [JsonPropertyName("value")]
    public required IReadOnlyList<string> Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of parent tables that contribute to this inherited constraint.
    /// </summary>
    [JsonPropertyName("sources")]
    public required IReadOnlyList<InheritedAllowedResultReceiversSource> Sources
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InheritedAllowedResultReceivers? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Value.ValueEquals(other.Value)
            && Sources.ValueEquals(other.Sources)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Value);
        hash.AddValue(Sources);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
