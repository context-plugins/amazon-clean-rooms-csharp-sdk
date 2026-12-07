using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record InheritedAllowedResultReceiversSource
{
    /// <summary>
    /// The name of the parent table.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the parent table.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the parent table.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeVariantHillsy Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The allowed result receiver account IDs defined on the parent table.
    /// </summary>
    [JsonPropertyName("value")]
    public required IReadOnlyList<string> Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services account ID of the member who owns the parent table.
    /// </summary>
    [JsonPropertyName("sourceAccountId")]
    public required string SourceAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InheritedAllowedResultReceiversSource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Id.ValueEquals(other.Id)
            && Type.ValueEquals(other.Type)
            && Value.ValueEquals(other.Value)
            && SourceAccountId.ValueEquals(other.SourceAccountId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Id);
        hash.AddValue(Type);
        hash.AddValue(Value);
        hash.AddValue(SourceAccountId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
