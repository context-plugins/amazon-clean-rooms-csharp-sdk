using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record CreateConfiguredTableAssociationAnalysisRuleOutput
{
    [JsonPropertyName("analysisRule")]
    public required ConfiguredTableAssociationAnalysisRule AnalysisRule
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
