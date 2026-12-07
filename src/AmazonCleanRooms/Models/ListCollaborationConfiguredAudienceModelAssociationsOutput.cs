using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record ListCollaborationConfiguredAudienceModelAssociationsOutput
{
    /// <summary>
    /// The metadata of the configured audience model association within a collaboration.
    /// </summary>
    [JsonPropertyName("collaborationConfiguredAudienceModelAssociationSummaries")]
    public required IReadOnlyList<CollaborationConfiguredAudienceModelAssociationSummary> CollaborationConfiguredAudienceModelAssociationSummaries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The pagination token that's used to fetch the next set of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListCollaborationConfiguredAudienceModelAssociationsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CollaborationConfiguredAudienceModelAssociationSummaries.ValueEquals(
                other.CollaborationConfiguredAudienceModelAssociationSummaries)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CollaborationConfiguredAudienceModelAssociationSummaries);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
