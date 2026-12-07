using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record IdNamespaceAssociationInputReferenceProperties
{
    /// <summary>
    /// The ID namespace type for this ID namespace association.
    /// </summary>
    [JsonPropertyName("idNamespaceType")]
    public required IdNamespaceType IdNamespaceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Defines how ID mapping workflows are supported for this ID namespace association.
    /// </summary>
    [JsonPropertyName("idMappingWorkflowsSupported")]
    public required IReadOnlyList<IReadOnlyDictionary<string, JsonElement>> IdMappingWorkflowsSupported
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionaries();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IdNamespaceAssociationInputReferenceProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IdNamespaceType.ValueEquals(other.IdNamespaceType)
            && IdMappingWorkflowsSupported.ValueEquals(other.IdMappingWorkflowsSupported)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IdNamespaceType);
        hash.AddValue(IdMappingWorkflowsSupported);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
