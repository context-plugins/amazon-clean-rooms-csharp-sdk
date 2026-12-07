using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record ProtectedQuerySummary
{
    /// <summary>
    /// The unique ID of the protected query.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ID for the membership that initiated the protected query.
    /// </summary>
    [JsonPropertyName("membershipId")]
    public required string MembershipId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ARN for the membership that initiated the protected query.
    /// </summary>
    [JsonPropertyName("membershipArn")]
    public required string MembershipArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time the protected query was created.
    /// </summary>
    [JsonPropertyName("createTime")]
    public required string CreateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the protected query.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The receiver configuration.
    /// </summary>
    [JsonPropertyName("receiverConfigurations")]
    public required IReadOnlyList<ReceiverConfiguration> ReceiverConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The account ID of the member that pays for the query compute costs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryComputePayerAccountId")]
    public string? QueryComputePayerAccountId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("intermediateTableConfiguration")]
    public IntermediateTableOutputConfiguration? IntermediateTableConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProtectedQuerySummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && MembershipId.ValueEquals(other.MembershipId)
            && MembershipArn.ValueEquals(other.MembershipArn)
            && CreateTime.ValueEquals(other.CreateTime)
            && Status.ValueEquals(other.Status)
            && ReceiverConfigurations.ValueEquals(other.ReceiverConfigurations)
            && QueryComputePayerAccountId.ValueEquals(other.QueryComputePayerAccountId)
            && IntermediateTableConfiguration.ValueEquals(other.IntermediateTableConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(MembershipId);
        hash.AddValue(MembershipArn);
        hash.AddValue(CreateTime);
        hash.AddValue(Status);
        hash.AddValue(ReceiverConfigurations);
        hash.AddValue(QueryComputePayerAccountId);
        hash.AddValue(IntermediateTableConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
