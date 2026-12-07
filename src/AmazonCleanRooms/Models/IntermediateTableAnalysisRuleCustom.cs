using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record IntermediateTableAnalysisRuleCustom
{
    /// <summary>
    /// The list of allowed analyses that can be performed on the intermediate table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedAnalyses")]
    public IReadOnlyList<string>? AllowedAnalyses { get; init; }

    /// <summary>
    /// The setting that controls whether additional analyses are allowed on the intermediate table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalAnalyses")]
    public AdditionalAnalysesIntermediateTableAnalysisRuleCustom? AdditionalAnalyses { get; init; }

    /// <summary>
    /// The list of allowed additional analyses for the intermediate table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedAdditionalAnalyses")]
    public IReadOnlyList<string>? AllowedAdditionalAnalyses { get; init; }

    /// <summary>
    /// The list of Amazon Web Services account IDs for the allowed analysis providers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedAnalysisProviders")]
    public IReadOnlyList<string>? AllowedAnalysisProviders { get; init; }

    /// <summary>
    /// The list of Amazon Web Services account IDs that are allowed to receive results from queries run on the intermediate table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedResultReceivers")]
    public IReadOnlyList<string>? AllowedResultReceivers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("differentialPrivacy")]
    public DifferentialPrivacyConfiguration? DifferentialPrivacy { get; init; }

    /// <summary>
    /// The list of columns that are not allowed in the query output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disallowedOutputColumns")]
    public IReadOnlyList<string>? DisallowedOutputColumns { get; init; }

    /// <summary>
    /// The aggregation thresholds that each query output group must satisfy. Clean Rooms filters out any group that represents fewer than the specified number of distinct identities. You can specify at most one threshold. You can't use aggregation thresholds with differential privacy, or when allowedAnalyses allows only jobs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aggregationThresholds")]
    public IReadOnlyList<AggregationThreshold>? AggregationThresholds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("comparisonControls")]
    public ComparisonControls? ComparisonControls { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IntermediateTableAnalysisRuleCustom? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AllowedAnalyses.ValueEquals(other.AllowedAnalyses)
            && AdditionalAnalyses.ValueEquals(other.AdditionalAnalyses)
            && AllowedAdditionalAnalyses.ValueEquals(other.AllowedAdditionalAnalyses)
            && AllowedAnalysisProviders.ValueEquals(other.AllowedAnalysisProviders)
            && AllowedResultReceivers.ValueEquals(other.AllowedResultReceivers)
            && DifferentialPrivacy.ValueEquals(other.DifferentialPrivacy)
            && DisallowedOutputColumns.ValueEquals(other.DisallowedOutputColumns)
            && AggregationThresholds.ValueEquals(other.AggregationThresholds)
            && ComparisonControls.ValueEquals(other.ComparisonControls)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AllowedAnalyses);
        hash.AddValue(AdditionalAnalyses);
        hash.AddValue(AllowedAdditionalAnalyses);
        hash.AddValue(AllowedAnalysisProviders);
        hash.AddValue(AllowedResultReceivers);
        hash.AddValue(DifferentialPrivacy);
        hash.AddValue(DisallowedOutputColumns);
        hash.AddValue(AggregationThresholds);
        hash.AddValue(ComparisonControls);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
