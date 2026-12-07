using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record DifferentialPrivacyParameters
{
    /// <summary>
    /// Provides the sensitivity parameters that you can use to better understand the total amount of noise in query results.
    /// </summary>
    [JsonPropertyName("sensitivityParameters")]
    public required IReadOnlyList<DifferentialPrivacySensitivityParameters> SensitivityParameters
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DifferentialPrivacyParameters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SensitivityParameters.ValueEquals(other.SensitivityParameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SensitivityParameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
