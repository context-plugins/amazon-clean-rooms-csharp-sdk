using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record ListTagsForResourceOutput
{
    /// <summary>
    /// A map of objects specifying each key name and value.
    /// </summary>
    [JsonPropertyName("tags")]
    public required IReadOnlyDictionary<string, string> Tags
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListTagsForResourceOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
