using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record ProtectedQueryS3OutputConfiguration
{
    /// <summary>
    /// Intended file format of the result.
    /// </summary>
    [JsonPropertyName("resultFormat")]
    public required ResultFormat ResultFormat
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The S3 bucket to unload the protected query results.
    /// </summary>
    [JsonPropertyName("bucket")]
    public required string Bucket
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The S3 prefix to unload the protected query results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("keyPrefix")]
    public string? KeyPrefix { get; init; }

    /// <summary>
    /// Indicates whether files should be output as a single file (TRUE) or output as multiple files (FALSE). This parameter is only supported for analyses with the Spark analytics engine.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("singleFileOutput")]
    public bool? SingleFileOutput { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
