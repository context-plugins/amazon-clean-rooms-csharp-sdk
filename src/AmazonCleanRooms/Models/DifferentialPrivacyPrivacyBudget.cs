using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record DifferentialPrivacyPrivacyBudget
{
    /// <summary>
    /// This information includes the configured epsilon value and the utility in terms of total aggregations, as well as the remaining aggregations.
    /// </summary>
    [JsonPropertyName("aggregations")]
    public required IReadOnlyList<DifferentialPrivacyPrivacyBudgetAggregation> Aggregations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The epsilon value that you configured.
    /// </summary>
    [JsonPropertyName("epsilon")]
    public required int Epsilon { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DifferentialPrivacyPrivacyBudget? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Aggregations.ValueEquals(other.Aggregations)
            && Epsilon.ValueEquals(other.Epsilon)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Aggregations);
        hash.AddValue(Epsilon);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
