using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record MembershipSummary
{
    /// <summary>
    /// The unique ID for the membership's collaboration.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ARN for the membership.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ARN for the membership's associated collaboration.
    /// </summary>
    [JsonPropertyName("collaborationArn")]
    public required string CollaborationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ID for the membership's collaboration.
    /// </summary>
    [JsonPropertyName("collaborationId")]
    public required string CollaborationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the Amazon Web Services principal that created the collaboration. Currently only supports Amazon Web Services account ID.
    /// </summary>
    [JsonPropertyName("collaborationCreatorAccountId")]
    public required string CollaborationCreatorAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The display name of the collaboration creator.
    /// </summary>
    [JsonPropertyName("collaborationCreatorDisplayName")]
    public required string CollaborationCreatorDisplayName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name for the membership's collaboration.
    /// </summary>
    [JsonPropertyName("collaborationName")]
    public required string CollaborationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time when the membership was created.
    /// </summary>
    [JsonPropertyName("createTime")]
    public required string CreateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time the membership metadata was last updated.
    /// </summary>
    [JsonPropertyName("updateTime")]
    public required string UpdateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the membership.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The abilities granted to the collaboration member.
    /// </summary>
    [JsonPropertyName("memberAbilities")]
    public required IReadOnlyList<MemberAbility> MemberAbilities
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mlMemberAbilities")]
    public MlMemberAbilities? MlMemberAbilities { get; init; }

    [JsonPropertyName("paymentConfiguration")]
    public required MembershipPaymentConfiguration PaymentConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MembershipSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Arn.ValueEquals(other.Arn)
            && CollaborationArn.ValueEquals(other.CollaborationArn)
            && CollaborationId.ValueEquals(other.CollaborationId)
            && CollaborationCreatorAccountId.ValueEquals(other.CollaborationCreatorAccountId)
            && CollaborationCreatorDisplayName.ValueEquals(other.CollaborationCreatorDisplayName)
            && CollaborationName.ValueEquals(other.CollaborationName)
            && CreateTime.ValueEquals(other.CreateTime)
            && UpdateTime.ValueEquals(other.UpdateTime)
            && Status.ValueEquals(other.Status)
            && MemberAbilities.ValueEquals(other.MemberAbilities)
            && MlMemberAbilities.ValueEquals(other.MlMemberAbilities)
            && PaymentConfiguration.ValueEquals(other.PaymentConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Arn);
        hash.AddValue(CollaborationArn);
        hash.AddValue(CollaborationId);
        hash.AddValue(CollaborationCreatorAccountId);
        hash.AddValue(CollaborationCreatorDisplayName);
        hash.AddValue(CollaborationName);
        hash.AddValue(CreateTime);
        hash.AddValue(UpdateTime);
        hash.AddValue(Status);
        hash.AddValue(MemberAbilities);
        hash.AddValue(MlMemberAbilities);
        hash.AddValue(PaymentConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
