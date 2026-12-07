using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record Change
{
    /// <summary>
    /// The type of specification for this change.
    /// </summary>
    [JsonPropertyName("specificationType")]
    public required SpecificationType SpecificationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("specification")]
    public required ChangeSpecification Specification
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of change types that were applied.
    /// </summary>
    [JsonPropertyName("types")]
    public required IReadOnlyList<TypeAwsCleanRoomsServiceChangerequestsApi> Types
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Change? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SpecificationType.ValueEquals(other.SpecificationType)
            && Specification.ValueEquals(other.Specification)
            && Types.ValueEquals(other.Types)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SpecificationType);
        hash.AddValue(Specification);
        hash.AddValue(Types);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
