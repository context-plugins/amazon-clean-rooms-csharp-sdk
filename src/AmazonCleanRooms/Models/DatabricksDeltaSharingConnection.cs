using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record DatabricksDeltaSharingConnection
{
    /// <summary>
    /// The base URL of a Delta Sharing server that hosts shared datasets.
    /// </summary>
    [JsonPropertyName("deltaShareEndpoint")]
    public required string DeltaShareEndpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Name of the Share used for OpenSharing (Delta Sharing) the Databricks Table.
    /// </summary>
    [JsonPropertyName("shareName")]
    public required string ShareName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
