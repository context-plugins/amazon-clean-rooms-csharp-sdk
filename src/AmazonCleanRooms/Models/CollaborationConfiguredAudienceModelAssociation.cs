using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record CollaborationConfiguredAudienceModelAssociation
{
    /// <summary>
    /// The identifier of the configured audience model association.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the configured audience model association.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier for the collaboration that the configured audience model associations belong to. Accepts collaboration ID.
    /// </summary>
    [JsonPropertyName("collaborationId")]
    public required string CollaborationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ARN for the configured audience model's associated collaboration.
    /// </summary>
    [JsonPropertyName("collaborationArn")]
    public required string CollaborationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the configure audience model.
    /// </summary>
    [JsonPropertyName("configuredAudienceModelArn")]
    public required string ConfiguredAudienceModelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the configured audience model association.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the configured audience model association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The identifier used to reference members of the collaboration. Only supports Amazon Web Services account ID.
    /// </summary>
    [JsonPropertyName("creatorAccountId")]
    public required string CreatorAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time at which the configured audience model association was created.
    /// </summary>
    [JsonPropertyName("createTime")]
    public required string CreateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The most recent time at which the configured audience model association was updated.
    /// </summary>
    [JsonPropertyName("updateTime")]
    public required string UpdateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
