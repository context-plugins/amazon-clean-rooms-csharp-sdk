using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record MembershipsConfiguredTableAssociationsAnalysisRuleRequest
{
    /// <summary>
    /// The type of analysis rule.
    /// </summary>
    [JsonPropertyName("analysisRuleType")]
    public required AnalysisRuleType AnalysisRuleType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("analysisRulePolicy")]
    public required ConfiguredTableAssociationAnalysisRulePolicy AnalysisRulePolicy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
