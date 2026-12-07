using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record MembershipsRequest
{
    /// <summary>
    /// The unique ID for the associated collaboration.
    /// </summary>
    [JsonPropertyName("collaborationIdentifier")]
    public required string CollaborationIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An indicator as to whether query logging has been enabled or disabled for the membership. When ENABLED, Clean Rooms logs details about queries run within this collaboration and those logs can be viewed in Amazon CloudWatch Logs. The default value is DISABLED.
    /// </summary>
    [JsonPropertyName("queryLogStatus")]
    public required QueryLogStatusAwsCleanRoomsServiceMembershipsApi QueryLogStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An indicator as to whether job logging has been enabled or disabled for the collaboration. When ENABLED, Clean Rooms logs details about jobs run within this collaboration and those logs can be viewed in Amazon CloudWatch Logs. The default value is DISABLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobLogStatus")]
    public JobLogStatus? JobLogStatus { get; init; }

    /// <summary>
    /// An optional label that you can assign to a resource when you create it. Each tag consists of a key and an optional value, both of which you define. When you use tagging, you can also use tag-based access control in IAM policies to control access to this resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultResultConfiguration")]
    public MembershipProtectedQueryResultConfiguration? DefaultResultConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultJobResultConfiguration")]
    public MembershipProtectedJobResultConfiguration? DefaultJobResultConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paymentConfiguration")]
    public MembershipPaymentConfiguration? PaymentConfiguration { get; init; }

    /// <summary>
    /// An indicator as to whether Amazon CloudWatch metrics have been enabled or disabled for the membership. Amazon CloudWatch metrics are only available when the collaboration has metrics enabled. This option can be set by collaboration members who have the ability to run queries (analysis runners) or by members who are configured as payers. When true, metrics about query execution are collected in Amazon CloudWatch. The default value is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isMetricsEnabled")]
    public bool? IsMetricsEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MembershipsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CollaborationIdentifier.ValueEquals(other.CollaborationIdentifier)
            && QueryLogStatus.ValueEquals(other.QueryLogStatus)
            && JobLogStatus.ValueEquals(other.JobLogStatus)
            && Tags.ValueEquals(other.Tags)
            && DefaultResultConfiguration.ValueEquals(other.DefaultResultConfiguration)
            && DefaultJobResultConfiguration.ValueEquals(other.DefaultJobResultConfiguration)
            && PaymentConfiguration.ValueEquals(other.PaymentConfiguration)
            && IsMetricsEnabled.ValueEquals(other.IsMetricsEnabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CollaborationIdentifier);
        hash.AddValue(QueryLogStatus);
        hash.AddValue(JobLogStatus);
        hash.AddValue(Tags);
        hash.AddValue(DefaultResultConfiguration);
        hash.AddValue(DefaultJobResultConfiguration);
        hash.AddValue(PaymentConfiguration);
        hash.AddValue(IsMetricsEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
