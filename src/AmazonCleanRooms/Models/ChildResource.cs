using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record ChildResource
{
    /// <summary>
    /// The unique identifier of the child resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceId")]
    public string? ResourceId { get; init; }

    /// <summary>
    /// The type of the child resource.
    /// </summary>
    [JsonPropertyName("resourceType")]
    public string ResourceType { get; } = "INTERMEDIATE_TABLE";

    /// <summary>
    /// The name of the child resource.
    /// </summary>
    [JsonPropertyName("resourceName")]
    public required string ResourceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services account ID of the member who owns the child resource.
    /// </summary>
    [JsonPropertyName("ownerAccountId")]
    public required string OwnerAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the child resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceStatus")]
    public ResourceStatus? ResourceStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
