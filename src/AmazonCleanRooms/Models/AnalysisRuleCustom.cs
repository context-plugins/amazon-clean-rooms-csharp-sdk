using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record AnalysisRuleCustom
{
    /// <summary>
    /// The ARN of the analysis templates that are allowed by the custom analysis rule.
    /// </summary>
    [JsonPropertyName("allowedAnalyses")]
    public required IReadOnlyList<string> AllowedAnalyses
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IDs of the Amazon Web Services accounts that are allowed to query by the custom analysis rule. Required when allowedAnalyses is ANY_QUERY.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedAnalysisProviders")]
    public IReadOnlyList<string>? AllowedAnalysisProviders { get; init; }

    /// <summary>
    /// An indicator as to whether additional analyses (such as Clean Rooms ML) can be applied to the output of the direct query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalAnalyses")]
    public AdditionalAnalyses? AdditionalAnalyses { get; init; }

    /// <summary>
    /// A list of columns that aren't allowed to be shown in the query output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disallowedOutputColumns")]
    public IReadOnlyList<string>? DisallowedOutputColumns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("differentialPrivacy")]
    public DifferentialPrivacyConfiguration? DifferentialPrivacy { get; init; }

    /// <summary>
    /// The aggregation thresholds that each query output group must satisfy. Clean Rooms filters out any group that represents fewer than the specified number of distinct identities. You can specify at most one threshold. You can't use aggregation thresholds with differential privacy, or when allowedAnalyses allows only jobs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aggregationThresholds")]
    public IReadOnlyList<AggregationThreshold>? AggregationThresholds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("comparisonControls")]
    public ComparisonControls? ComparisonControls { get; init; }

    /// <summary>
    /// The list of Amazon Web Services account IDs that are allowed to receive results from queries run on the configured table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedResultReceivers")]
    public IReadOnlyList<string>? AllowedResultReceivers { get; init; }

    /// <summary>
    /// The list of allowed additional analyses for the custom analysis rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedAdditionalAnalyses")]
    public IReadOnlyList<string>? AllowedAdditionalAnalyses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AnalysisRuleCustom? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AllowedAnalyses.ValueEquals(other.AllowedAnalyses)
            && AllowedAnalysisProviders.ValueEquals(other.AllowedAnalysisProviders)
            && AdditionalAnalyses.ValueEquals(other.AdditionalAnalyses)
            && DisallowedOutputColumns.ValueEquals(other.DisallowedOutputColumns)
            && DifferentialPrivacy.ValueEquals(other.DifferentialPrivacy)
            && AggregationThresholds.ValueEquals(other.AggregationThresholds)
            && ComparisonControls.ValueEquals(other.ComparisonControls)
            && AllowedResultReceivers.ValueEquals(other.AllowedResultReceivers)
            && AllowedAdditionalAnalyses.ValueEquals(other.AllowedAdditionalAnalyses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AllowedAnalyses);
        hash.AddValue(AllowedAnalysisProviders);
        hash.AddValue(AdditionalAnalyses);
        hash.AddValue(DisallowedOutputColumns);
        hash.AddValue(DifferentialPrivacy);
        hash.AddValue(AggregationThresholds);
        hash.AddValue(ComparisonControls);
        hash.AddValue(AllowedResultReceivers);
        hash.AddValue(AllowedAdditionalAnalyses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
