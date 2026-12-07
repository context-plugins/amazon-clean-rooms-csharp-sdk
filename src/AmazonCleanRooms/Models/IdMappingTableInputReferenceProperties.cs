using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record IdMappingTableInputReferenceProperties
{
    /// <summary>
    /// The input source of the ID mapping table.
    /// </summary>
    [JsonPropertyName("idMappingTableInputSource")]
    public required IReadOnlyList<IdMappingTableInputSource> IdMappingTableInputSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IdMappingTableInputReferenceProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IdMappingTableInputSource.ValueEquals(other.IdMappingTableInputSource)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IdMappingTableInputSource);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
