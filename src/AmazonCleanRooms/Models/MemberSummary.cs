using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record MemberSummary
{
    /// <summary>
    /// The identifier used to reference members of the collaboration. Currently only supports Amazon Web Services account ID.
    /// </summary>
    [JsonPropertyName("accountId")]
    public required string AccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the member.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The member's display name.
    /// </summary>
    [JsonPropertyName("displayName")]
    public required string DisplayName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The abilities granted to the collaboration member.
    /// </summary>
    [JsonPropertyName("abilities")]
    public required IReadOnlyList<Ability> Abilities
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mlAbilities")]
    public MlMemberAbilities? MlAbilities { get; init; }

    /// <summary>
    /// The time when the member was created.
    /// </summary>
    [JsonPropertyName("createTime")]
    public required string CreateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time the member metadata was last updated.
    /// </summary>
    [JsonPropertyName("updateTime")]
    public required string UpdateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ID for the member's associated membership, if present.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("membershipId")]
    public string? MembershipId { get; init; }

    /// <summary>
    /// The unique ARN for the member's associated membership, if present.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("membershipArn")]
    public string? MembershipArn { get; init; }

    [JsonPropertyName("paymentConfiguration")]
    public required PaymentConfiguration PaymentConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MemberSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountId.ValueEquals(other.AccountId)
            && Status.ValueEquals(other.Status)
            && DisplayName.ValueEquals(other.DisplayName)
            && Abilities.ValueEquals(other.Abilities)
            && MlAbilities.ValueEquals(other.MlAbilities)
            && CreateTime.ValueEquals(other.CreateTime)
            && UpdateTime.ValueEquals(other.UpdateTime)
            && MembershipId.ValueEquals(other.MembershipId)
            && MembershipArn.ValueEquals(other.MembershipArn)
            && PaymentConfiguration.ValueEquals(other.PaymentConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountId);
        hash.AddValue(Status);
        hash.AddValue(DisplayName);
        hash.AddValue(Abilities);
        hash.AddValue(MlAbilities);
        hash.AddValue(CreateTime);
        hash.AddValue(UpdateTime);
        hash.AddValue(MembershipId);
        hash.AddValue(MembershipArn);
        hash.AddValue(PaymentConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
