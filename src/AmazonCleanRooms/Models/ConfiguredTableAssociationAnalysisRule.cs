using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record ConfiguredTableAssociationAnalysisRule
{
    /// <summary>
    /// The membership identifier for the configured table association analysis rule.
    /// </summary>
    [JsonPropertyName("membershipIdentifier")]
    public required string MembershipIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier for the configured table association.
    /// </summary>
    [JsonPropertyName("configuredTableAssociationId")]
    public required string ConfiguredTableAssociationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the configured table association.
    /// </summary>
    [JsonPropertyName("configuredTableAssociationArn")]
    public required string ConfiguredTableAssociationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("policy")]
    public required ConfiguredTableAssociationAnalysisRulePolicy Policy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the configured table association analysis rule.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeConfiguredTableAssociationAnalysisRule Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The creation time of the configured table association analysis rule.
    /// </summary>
    [JsonPropertyName("createTime")]
    public required string CreateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The update time of the configured table association analysis rule.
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
