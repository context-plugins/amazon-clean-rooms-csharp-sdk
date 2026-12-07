using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record UpdateIntermediateTableAnalysisRuleOutput
{
    [JsonPropertyName("analysisRule")]
    public required IntermediateTableAnalysisRule AnalysisRule
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
