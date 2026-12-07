using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record ConfiguredTableAssociationAnalysisRuleCustom
{
    /// <summary>
    /// The list of collaboration members who are allowed to receive results of queries run with this configured table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedResultReceivers")]
    public IReadOnlyList<string>? AllowedResultReceivers { get; init; }

    /// <summary>
    /// The list of resources or wildcards (ARNs) that are allowed to perform additional analysis on query output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedAdditionalAnalyses")]
    public IReadOnlyList<string>? AllowedAdditionalAnalyses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConfiguredTableAssociationAnalysisRuleCustom? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AllowedResultReceivers.ValueEquals(other.AllowedResultReceivers)
            && AllowedAdditionalAnalyses.ValueEquals(other.AllowedAdditionalAnalyses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AllowedResultReceivers);
        hash.AddValue(AllowedAdditionalAnalyses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
