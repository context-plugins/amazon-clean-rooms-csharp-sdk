using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record IdMappingTableSchemaTypeProperties
{
    /// <summary>
    /// Defines which ID namespace associations are used to create the ID mapping table.
    /// </summary>
    [JsonPropertyName("idMappingTableInputSource")]
    public required IReadOnlyList<IdMappingTableInputSourceAwsCleanRoomsServiceOperationsApi> IdMappingTableInputSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the ID mapping table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idMappingTableId")]
    public string? IdMappingTableId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IdMappingTableSchemaTypeProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IdMappingTableInputSource.ValueEquals(other.IdMappingTableInputSource)
            && IdMappingTableId.ValueEquals(other.IdMappingTableId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IdMappingTableInputSource);
        hash.AddValue(IdMappingTableId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
