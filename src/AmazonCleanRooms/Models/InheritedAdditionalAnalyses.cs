using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record InheritedAdditionalAnalyses
{
    /// <summary>
    /// The effective additional analyses setting inherited from parent tables.
    /// </summary>
    [JsonPropertyName("value")]
    public required Value Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of parent tables that contribute to this inherited constraint.
    /// </summary>
    [JsonPropertyName("sources")]
    public required IReadOnlyList<InheritedAdditionalAnalysesSource> Sources
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InheritedAdditionalAnalyses? other)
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
