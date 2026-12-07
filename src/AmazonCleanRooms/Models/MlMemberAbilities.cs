using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record MlMemberAbilities
{
    /// <summary>
    /// The custom ML member abilities for a collaboration member.
    /// </summary>
    [JsonPropertyName("customMLMemberAbilities")]
    public required IReadOnlyList<CustomMlMemberAbility> CustomMlMemberAbilities
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MlMemberAbilities? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CustomMlMemberAbilities.ValueEquals(other.CustomMlMemberAbilities)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CustomMlMemberAbilities);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
