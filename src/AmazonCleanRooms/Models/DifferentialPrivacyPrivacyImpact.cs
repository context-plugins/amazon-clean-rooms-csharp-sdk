using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record DifferentialPrivacyPrivacyImpact
{
    /// <summary>
    /// The number of aggregation functions that you can perform.
    /// </summary>
    [JsonPropertyName("aggregations")]
    public required IReadOnlyList<DifferentialPrivacyPreviewAggregation> Aggregations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DifferentialPrivacyPrivacyImpact? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Aggregations.ValueEquals(other.Aggregations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Aggregations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
