using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record PopulateIntermediateTableOutput
{
    /// <summary>
    /// The identifier for the protected query execution that populated the intermediate table.
    /// </summary>
    [JsonPropertyName("analysisId")]
    public required string AnalysisId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of analysis performed to populate the intermediate table.
    /// </summary>
    [JsonPropertyName("analysisType")]
    public string AnalysisType { get; } = "QUERY";

    /// <summary>
    /// The unique identifier of the version created by this population operation.
    /// </summary>
    [JsonPropertyName("versionId")]
    public required string VersionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
