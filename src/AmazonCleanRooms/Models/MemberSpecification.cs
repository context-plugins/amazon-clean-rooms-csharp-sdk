using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record MemberSpecification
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

    /// <summary>
    /// The member's display name.
    /// </summary>
    [JsonPropertyName("displayName")]
    public required string DisplayName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paymentConfiguration")]
    public PaymentConfiguration? PaymentConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MemberSpecification? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountId.ValueEquals(other.AccountId)
            && MemberAbilities.ValueEquals(other.MemberAbilities)
            && MlMemberAbilities.ValueEquals(other.MlMemberAbilities)
            && DisplayName.ValueEquals(other.DisplayName)
            && PaymentConfiguration.ValueEquals(other.PaymentConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountId);
        hash.AddValue(MemberAbilities);
        hash.AddValue(MlMemberAbilities);
        hash.AddValue(DisplayName);
        hash.AddValue(PaymentConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
