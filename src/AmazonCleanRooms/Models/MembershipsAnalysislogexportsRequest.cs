using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record MembershipsAnalysislogexportsRequest
{
    /// <summary>
    /// The unique identifier of the protected query that you want to export the analysis logs for.
    /// </summary>
    [JsonPropertyName("analysisId")]
    public required string AnalysisId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of analysis that the logs are exported for. Currently, only PROTECTED_QUERY is supported.
    /// </summary>
    [JsonPropertyName("analysisType")]
    public string AnalysisType { get; } = "PROTECTED_QUERY";

    [JsonPropertyName("resultConfiguration")]
    public required AnalysisLogExportResultConfiguration ResultConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
