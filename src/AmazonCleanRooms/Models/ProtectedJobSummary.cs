using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record ProtectedJobSummary
{
    /// <summary>
    /// The ID of the protected job.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ID for the membership that initiated the protected job.
    /// </summary>
    [JsonPropertyName("membershipId")]
    public required string MembershipId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ARN for the membership that initiated the protected job.
    /// </summary>
    [JsonPropertyName("membershipArn")]
    public required string MembershipArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time the protected job was created.
    /// </summary>
    [JsonPropertyName("createTime")]
    public required string CreateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the protected job.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAwsCleanRoomsServiceProtectedjobsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The receiver configurations for the protected job.
    /// </summary>
    [JsonPropertyName("receiverConfigurations")]
    public required IReadOnlyList<ProtectedJobReceiverConfiguration> ReceiverConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The account ID of the member that pays for the job compute costs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobComputePayerAccountId")]
    public string? JobComputePayerAccountId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProtectedJobSummary? other)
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
            && JobComputePayerAccountId.ValueEquals(other.JobComputePayerAccountId)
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
        hash.AddValue(JobComputePayerAccountId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
