using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record ListCollaborationPrivacyBudgetTemplatesOutput
{
    /// <summary>
    /// The pagination token that's used to fetch the next set of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// An array that summarizes the collaboration privacy budget templates. The summary includes collaboration information, creation information, the privacy budget type.
    /// </summary>
    [JsonPropertyName("collaborationPrivacyBudgetTemplateSummaries")]
    public required IReadOnlyList<CollaborationPrivacyBudgetTemplateSummary> CollaborationPrivacyBudgetTemplateSummaries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListCollaborationPrivacyBudgetTemplatesOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NextToken.ValueEquals(other.NextToken)
            && CollaborationPrivacyBudgetTemplateSummaries.ValueEquals(
                other.CollaborationPrivacyBudgetTemplateSummaries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NextToken);
        hash.AddValue(CollaborationPrivacyBudgetTemplateSummaries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
