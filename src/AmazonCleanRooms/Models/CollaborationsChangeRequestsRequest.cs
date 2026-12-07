using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record CollaborationsChangeRequestsRequest
{
    /// <summary>
    /// The list of changes to apply to the collaboration. Each change specifies the type of modification and the details of what should be changed.
    /// </summary>
    [JsonPropertyName("changes")]
    public required IReadOnlyList<ChangeInput> Changes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CollaborationsChangeRequestsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Changes.ValueEquals(other.Changes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Changes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
