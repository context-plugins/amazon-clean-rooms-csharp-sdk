using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record MembershipsProtectedQueriesRequest
{
    /// <summary>
    /// The target status of a query. Used to update the execution status of a currently running query.
    /// </summary>
    [JsonPropertyName("targetStatus")]
    public required string TargetStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
