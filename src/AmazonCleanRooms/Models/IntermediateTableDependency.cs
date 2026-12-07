using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record IntermediateTableDependency
{
    /// <summary>
    /// The unique identifier of the dependency table.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the dependency table.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the dependency table.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeAwsCleanRoomsServiceIntermediatetablesApi Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of dependency, either direct or indirect. A direct dependency is a table explicitly referenced in the stored query. An indirect dependency is a table referenced through another intermediate table.
    /// </summary>
    [JsonPropertyName("parentType")]
    public required ParentType ParentType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services account ID of the member who owns the dependency table.
    /// </summary>
    [JsonPropertyName("creatorAccountId")]
    public required string CreatorAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
