using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record ConsolidatedPolicyCustom
{
    /// <summary>
    /// The allowed analyses.
    /// </summary>
    [JsonPropertyName("allowedAnalyses")]
    public required IReadOnlyList<string> AllowedAnalyses
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The allowed analysis providers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedAnalysisProviders")]
    public IReadOnlyList<string>? AllowedAnalysisProviders { get; init; }

    /// <summary>
    /// Additional analyses for the consolidated policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalAnalyses")]
    public AdditionalAnalysesConsolidatedPolicyCustom? AdditionalAnalyses { get; init; }

    /// <summary>
    /// Disallowed output columns
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disallowedOutputColumns")]
    public IReadOnlyList<string>? DisallowedOutputColumns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("differentialPrivacy")]
    public DifferentialPrivacyConfiguration? DifferentialPrivacy { get; init; }

    /// <summary>
    /// The aggregation thresholds for the consolidated policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aggregationThresholds")]
    public IReadOnlyList<AggregationThreshold>? AggregationThresholds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("comparisonControls")]
    public ComparisonControls? ComparisonControls { get; init; }

    /// <summary>
    /// The allowed result receivers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedResultReceivers")]
    public IReadOnlyList<string>? AllowedResultReceivers { get; init; }

    /// <summary>
    /// The additional analyses allowed by the consolidated policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedAdditionalAnalyses")]
    public IReadOnlyList<string>? AllowedAdditionalAnalyses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConsolidatedPolicyCustom? other)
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
