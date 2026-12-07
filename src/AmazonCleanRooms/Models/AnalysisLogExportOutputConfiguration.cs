using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record AnalysisLogExportOutputConfiguration
{
    [JsonPropertyName("s3")]
    public required AnalysisLogExportS3OutputConfiguration S3
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
