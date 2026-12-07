using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record ListPrivacyBudgetTemplatesOutput
{
    /// <summary>
    /// The pagination token that's used to fetch the next set of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// An array that summarizes the privacy budget templates. The summary includes collaboration information, creation information, and privacy budget type.
    /// </summary>
    [JsonPropertyName("privacyBudgetTemplateSummaries")]
    public required IReadOnlyList<PrivacyBudgetTemplateSummary> PrivacyBudgetTemplateSummaries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListPrivacyBudgetTemplatesOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NextToken.ValueEquals(other.NextToken)
            && PrivacyBudgetTemplateSummaries.ValueEquals(other.PrivacyBudgetTemplateSummaries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NextToken);
        hash.AddValue(PrivacyBudgetTemplateSummaries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
