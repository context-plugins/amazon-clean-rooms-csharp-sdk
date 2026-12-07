using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record MembershipsProtectedJobsRequestStartProtectedJob
{
    /// <summary>
    /// The type of protected job to start.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "PYSPARK";

    [JsonPropertyName("jobParameters")]
    public required ProtectedJobParameters JobParameters
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resultConfiguration")]
    public ProtectedJobResultConfigurationInput? ResultConfiguration { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("computeConfiguration")]
    public ProtectedJobComputeConfiguration? ComputeConfiguration { get; init; }

    /// <summary>
    /// The account ID of the member that pays for the job compute costs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobComputePayerAccountId")]
    public string? JobComputePayerAccountId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
