using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record CollaborationsRequest
{
    /// <summary>
    /// A list of initial members, not including the creator. This list is immutable.
    /// </summary>
    [JsonPropertyName("members")]
    public required IReadOnlyList<MemberSpecification> Members
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The display name for a collaboration.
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
    /// The abilities granted to the collaboration creator.
    /// </summary>
    [JsonPropertyName("creatorMemberAbilities")]
    public required IReadOnlyList<CreatorMemberAbility> CreatorMemberAbilities
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creatorMLMemberAbilities")]
    public MlMemberAbilities? CreatorMlMemberAbilities { get; init; }

    /// <summary>
    /// The display name of the collaboration creator.
    /// </summary>
    [JsonPropertyName("creatorDisplayName")]
    public required string CreatorDisplayName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// Specifies whether job logs are enabled for this collaboration. When ENABLED, Clean Rooms logs details about jobs run within this collaboration; those logs can be viewed in Amazon CloudWatch Logs. The default value is DISABLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobLogStatus")]
    public JobLogStatusCollaborationsRequest? JobLogStatus { get; init; }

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
    [JsonPropertyName("creatorPaymentConfiguration")]
    public PaymentConfiguration? CreatorPaymentConfiguration { get; init; }

    /// <summary>
    /// The analytics engine. After July 16, 2025, the CLEAN_ROOMS_SQL parameter will no longer be available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("analyticsEngine")]
    public AnalyticsEngineVariantUiwegg? AnalyticsEngine { get; init; }

    /// <summary>
    /// The types of change requests that are automatically approved for this collaboration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoApprovedChangeRequestTypes")]
    public IReadOnlyList<AutoApprovedChangeRequestType>? AutoApprovedChangeRequestTypes { get; init; }

    /// <summary>
    /// The Amazon Web Services Regions where collaboration query results can be stored. When specified, results can only be written to these Regions. This parameter enables you to meet your compliance and data governance requirements, and implement regional data governance policies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedResultRegions")]
    public IReadOnlyList<AllowedResultRegion>? AllowedResultRegions { get; init; }

    /// <summary>
    /// An indicator as to whether metrics have been enabled or disabled for the collaboration. When true, collaboration members can opt in to Amazon CloudWatch metrics for their membership queries. The default value is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isMetricsEnabled")]
    public bool? IsMetricsEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CollaborationsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Members.ValueEquals(other.Members)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && CreatorMemberAbilities.ValueEquals(other.CreatorMemberAbilities)
            && CreatorMlMemberAbilities.ValueEquals(other.CreatorMlMemberAbilities)
            && CreatorDisplayName.ValueEquals(other.CreatorDisplayName)
            && DataEncryptionMetadata.ValueEquals(other.DataEncryptionMetadata)
            && QueryLogStatus.ValueEquals(other.QueryLogStatus)
            && JobLogStatus.ValueEquals(other.JobLogStatus)
            && Tags.ValueEquals(other.Tags)
            && CreatorPaymentConfiguration.ValueEquals(other.CreatorPaymentConfiguration)
            && AnalyticsEngine.ValueEquals(other.AnalyticsEngine)
            && AutoApprovedChangeRequestTypes.ValueEquals(other.AutoApprovedChangeRequestTypes)
            && AllowedResultRegions.ValueEquals(other.AllowedResultRegions)
            && IsMetricsEnabled.ValueEquals(other.IsMetricsEnabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Members);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(CreatorMemberAbilities);
        hash.AddValue(CreatorMlMemberAbilities);
        hash.AddValue(CreatorDisplayName);
        hash.AddValue(DataEncryptionMetadata);
        hash.AddValue(QueryLogStatus);
        hash.AddValue(JobLogStatus);
        hash.AddValue(Tags);
        hash.AddValue(CreatorPaymentConfiguration);
        hash.AddValue(AnalyticsEngine);
        hash.AddValue(AutoApprovedChangeRequestTypes);
        hash.AddValue(AllowedResultRegions);
        hash.AddValue(IsMetricsEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
