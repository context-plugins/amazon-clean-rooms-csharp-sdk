using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record ListIdNamespaceAssociationsOutput
{
    /// <summary>
    /// The token value provided to access the next page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The summary information of the ID namespace associations that you requested.
    /// </summary>
    [JsonPropertyName("idNamespaceAssociationSummaries")]
    public required IReadOnlyList<IdNamespaceAssociationSummary> IdNamespaceAssociationSummaries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListIdNamespaceAssociationsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NextToken.ValueEquals(other.NextToken)
            && IdNamespaceAssociationSummaries.ValueEquals(other.IdNamespaceAssociationSummaries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NextToken);
        hash.AddValue(IdNamespaceAssociationSummaries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
