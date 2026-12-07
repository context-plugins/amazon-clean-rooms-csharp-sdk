using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record CollaborationSummary
{
    /// <summary>
    /// The identifier for the collaboration.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the collaboration.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A human-readable identifier provided by the collaboration owner. Display names are not unique.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier used to reference members of the collaboration. Currently only supports Amazon Web Services account ID.
    /// </summary>
    [JsonPropertyName("creatorAccountId")]
    public required string CreatorAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The display name of the collaboration creator.
    /// </summary>
    [JsonPropertyName("creatorDisplayName")]
    public required string CreatorDisplayName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time when the collaboration was created.
    /// </summary>
    [JsonPropertyName("createTime")]
    public required string CreateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time the collaboration metadata was last updated.
    /// </summary>
    [JsonPropertyName("updateTime")]
    public required string UpdateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of a member in a collaboration.
    /// </summary>
    [JsonPropertyName("memberStatus")]
    public required string MemberStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of a member in a collaboration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("membershipId")]
    public string? MembershipId { get; init; }

    /// <summary>
    /// The ARN of a member in a collaboration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("membershipArn")]
    public string? MembershipArn { get; init; }

    /// <summary>
    /// The analytics engine. After July 16, 2025, the CLEAN_ROOMS_SQL parameter will no longer be available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("analyticsEngine")]
    public AnalyticsEngineVariantUiwegg? AnalyticsEngine { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
