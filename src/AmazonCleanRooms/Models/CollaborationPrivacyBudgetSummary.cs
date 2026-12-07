using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record CollaborationPrivacyBudgetSummary
{
    /// <summary>
    /// The unique identifier of the collaboration privacy budget.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the collaboration privacy budget template.
    /// </summary>
    [JsonPropertyName("privacyBudgetTemplateId")]
    public required string PrivacyBudgetTemplateId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the collaboration privacy budget template.
    /// </summary>
    [JsonPropertyName("privacyBudgetTemplateArn")]
    public required string PrivacyBudgetTemplateArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the collaboration that includes this privacy budget.
    /// </summary>
    [JsonPropertyName("collaborationId")]
    public required string CollaborationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the collaboration that includes this privacy budget.
    /// </summary>
    [JsonPropertyName("collaborationArn")]
    public required string CollaborationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the account that created this privacy budget.
    /// </summary>
    [JsonPropertyName("creatorAccountId")]
    public required string CreatorAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of privacy budget template.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeCollaborationPrivacyBudgetSummary Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time at which the privacy budget was created.
    /// </summary>
    [JsonPropertyName("createTime")]
    public required string CreateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The most recent time at which the privacy budget was updated.
    /// </summary>
    [JsonPropertyName("updateTime")]
    public required string UpdateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("budget")]
    public required PrivacyBudget Budget
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
