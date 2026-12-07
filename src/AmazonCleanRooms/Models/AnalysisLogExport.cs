using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record AnalysisLogExport
{
    /// <summary>
    /// The unique identifier of the analysis log export.
    /// </summary>
    [JsonPropertyName("analysisLogExportId")]
    public required string AnalysisLogExportId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the protected query that the analysis logs were exported for.
    /// </summary>
    [JsonPropertyName("analysisId")]
    public required string AnalysisId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of analysis that the logs were exported for. Currently, only PROTECTED_QUERY is supported.
    /// </summary>
    [JsonPropertyName("analysisType")]
    public string AnalysisType { get; } = "PROTECTED_QUERY";

    /// <summary>
    /// The unique identifier of the membership that the analysis log export belongs to.
    /// </summary>
    [JsonPropertyName("membershipId")]
    public required string MembershipId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the analysis log export. Possible values are: IN_PROGRESS – The export is currently running. SUCCESS – The export completed successfully. FAILED – The export failed. See the error field for details.
    /// </summary>
    [JsonPropertyName("status")]
    public required Status Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("resultConfiguration")]
    public required AnalysisLogExportResultConfiguration ResultConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time the analysis log export was created.
    /// </summary>
    [JsonPropertyName("createTime")]
    public required string CreateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time the analysis log export was last updated.
    /// </summary>
    [JsonPropertyName("updateTime")]
    public required string UpdateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public AnalysisLogExportError? Error { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
