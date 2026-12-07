using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record ConsolidatedPolicyList
{
    /// <summary>
    /// The columns to join on.
    /// </summary>
    [JsonPropertyName("joinColumns")]
    public required IReadOnlyList<string> JoinColumns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The allowed join operators in the consolidated policy list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedJoinOperators")]
    public IReadOnlyList<string>? AllowedJoinOperators { get; init; }

    /// <summary>
    /// The columns in the consolidated policy list.
    /// </summary>
    [JsonPropertyName("listColumns")]
    public required IReadOnlyList<string> ListColumns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Additional analyses for the consolidated policy list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalAnalyses")]
    public AdditionalAnalysesConsolidatedPolicyList? AdditionalAnalyses { get; init; }

    /// <summary>
    /// The allowed result receivers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedResultReceivers")]
    public IReadOnlyList<string>? AllowedResultReceivers { get; init; }

    /// <summary>
    /// The additional analyses allowed by the consolidated policy list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedAdditionalAnalyses")]
    public IReadOnlyList<string>? AllowedAdditionalAnalyses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConsolidatedPolicyList? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JoinColumns.ValueEquals(other.JoinColumns)
            && AllowedJoinOperators.ValueEquals(other.AllowedJoinOperators)
            && ListColumns.ValueEquals(other.ListColumns)
            && AdditionalAnalyses.ValueEquals(other.AdditionalAnalyses)
            && AllowedResultReceivers.ValueEquals(other.AllowedResultReceivers)
            && AllowedAdditionalAnalyses.ValueEquals(other.AllowedAdditionalAnalyses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JoinColumns);
        hash.AddValue(AllowedJoinOperators);
        hash.AddValue(ListColumns);
        hash.AddValue(AdditionalAnalyses);
        hash.AddValue(AllowedResultReceivers);
        hash.AddValue(AllowedAdditionalAnalyses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
