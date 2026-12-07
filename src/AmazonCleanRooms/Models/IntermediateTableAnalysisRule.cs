using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record IntermediateTableAnalysisRule
{
    /// <summary>
    /// The unique identifier of the intermediate table associated with this analysis rule.
    /// </summary>
    [JsonPropertyName("intermediateTableIdentifier")]
    public required string IntermediateTableIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the intermediate table associated with this analysis rule.
    /// </summary>
    [JsonPropertyName("intermediateTableArn")]
    public required string IntermediateTableArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("analysisRulePolicy")]
    public required IntermediateTableAnalysisRulePolicy AnalysisRulePolicy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the analysis rule.
    /// </summary>
    [JsonPropertyName("analysisRuleType")]
    public string AnalysisRuleType { get; } = "CUSTOM";

    /// <summary>
    /// The time the analysis rule was created.
    /// </summary>
    [JsonPropertyName("createTime")]
    public required string CreateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time the analysis rule was last updated.
    /// </summary>
    [JsonPropertyName("updateTime")]
    public required string UpdateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
