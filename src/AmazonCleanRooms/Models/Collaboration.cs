using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record Collaboration
{
    /// <summary>
    /// The unique ID for the collaboration.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ARN for the collaboration.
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
    /// A description of the collaboration provided by the collaboration owner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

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
    /// A display name of the collaboration creator.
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
    /// The unique ID for your membership within the collaboration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("membershipId")]
    public string? MembershipId { get; init; }

    /// <summary>
    /// The unique ARN for your membership within the collaboration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("membershipArn")]
    public string? MembershipArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataEncryptionMetadata")]
    public DataEncryptionMetadata? DataEncryptionMetadata { get; init; }

    /// <summary>
    /// An indicator as to whether query logging has been enabled or disabled for the collaboration. When ENABLED, Clean Rooms logs details about queries run within this collaboration and those logs can be viewed in Amazon CloudWatch Logs. The default value is DISABLED.
    /// </summary>
    [JsonPropertyName("queryLogStatus")]
    public required QueryLogStatus QueryLogStatus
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
    /// The analytics engine for the collaboration. After July 16, 2025, the CLEAN_ROOMS_SQL parameter will no longer be available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("analyticsEngine")]
    public AnalyticsEngine? AnalyticsEngine { get; init; }

    /// <summary>
    /// The types of change requests that are automatically approved for this collaboration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoApprovedChangeTypes")]
    public IReadOnlyList<AutoApprovedChangeType>? AutoApprovedChangeTypes { get; init; }

    /// <summary>
    /// The Amazon Web Services Regions where collaboration query results can be stored. Returns the list of Region identifiers that were specified when the collaboration was created. This list is used to enforce regional storage policies and compliance requirements.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedResultRegions")]
    public IReadOnlyList<AllowedResultRegion>? AllowedResultRegions { get; init; }

    /// <summary>
    /// An indicator as to whether metrics are enabled for the collaboration. When true, collaboration members can opt in to Amazon CloudWatch metrics for their membership queries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isMetricsEnabled")]
    public bool? IsMetricsEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Collaboration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Arn.ValueEquals(other.Arn)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && CreatorAccountId.ValueEquals(other.CreatorAccountId)
            && CreatorDisplayName.ValueEquals(other.CreatorDisplayName)
            && CreateTime.ValueEquals(other.CreateTime)
            && UpdateTime.ValueEquals(other.UpdateTime)
            && MemberStatus.ValueEquals(other.MemberStatus)
            && MembershipId.ValueEquals(other.MembershipId)
            && MembershipArn.ValueEquals(other.MembershipArn)
            && DataEncryptionMetadata.ValueEquals(other.DataEncryptionMetadata)
            && QueryLogStatus.ValueEquals(other.QueryLogStatus)
            && JobLogStatus.ValueEquals(other.JobLogStatus)
            && AnalyticsEngine.ValueEquals(other.AnalyticsEngine)
            && AutoApprovedChangeTypes.ValueEquals(other.AutoApprovedChangeTypes)
            && AllowedResultRegions.ValueEquals(other.AllowedResultRegions)
            && IsMetricsEnabled.ValueEquals(other.IsMetricsEnabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Arn);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(CreatorAccountId);
        hash.AddValue(CreatorDisplayName);
        hash.AddValue(CreateTime);
        hash.AddValue(UpdateTime);
        hash.AddValue(MemberStatus);
        hash.AddValue(MembershipId);
        hash.AddValue(MembershipArn);
        hash.AddValue(DataEncryptionMetadata);
        hash.AddValue(QueryLogStatus);
        hash.AddValue(JobLogStatus);
        hash.AddValue(AnalyticsEngine);
        hash.AddValue(AutoApprovedChangeTypes);
        hash.AddValue(AllowedResultRegions);
        hash.AddValue(IsMetricsEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
