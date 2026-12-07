using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record MembershipsProtectedJobsRequest
{
    /// <summary>
    /// The target status of a protected job. Used to update the execution status of a currently running job.
    /// </summary>
    [JsonPropertyName("targetStatus")]
    public string TargetStatus { get; } = "CANCELLED";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
