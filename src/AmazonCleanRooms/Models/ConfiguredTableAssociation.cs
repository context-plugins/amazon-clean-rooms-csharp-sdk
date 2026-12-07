using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record ConfiguredTableAssociation
{
    /// <summary>
    /// The unique ARN for the configured table association.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ID for the configured table association.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ID for the configured table that the association refers to.
    /// </summary>
    [JsonPropertyName("configuredTableId")]
    public required string ConfiguredTableId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ARN for the configured table that the association refers to.
    /// </summary>
    [JsonPropertyName("configuredTableArn")]
    public required string ConfiguredTableArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ID for the membership this configured table association belongs to.
    /// </summary>
    [JsonPropertyName("membershipId")]
    public required string MembershipId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ARN for the membership this configured table association belongs to.
    /// </summary>
    [JsonPropertyName("membershipArn")]
    public required string MembershipArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The service will assume this role to access catalog metadata and query the table.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the configured table association, in lowercase. The table is identified by this name when running protected queries against the underlying data.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the configured table association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The analysis rule types for the configured table association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("analysisRuleTypes")]
    public IReadOnlyList<AnalysisRuleTypeVariantUrhsjb>? AnalysisRuleTypes { get; init; }

    /// <summary>
    /// The time the configured table association was created.
    /// </summary>
    [JsonPropertyName("createTime")]
    public required string CreateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time the configured table association was last updated.
    /// </summary>
    [JsonPropertyName("updateTime")]
    public required string UpdateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The child resources that depend on this configured table association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("childResources")]
    public IReadOnlyList<ChildResource>? ChildResources { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConfiguredTableAssociation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Id.ValueEquals(other.Id)
            && ConfiguredTableId.ValueEquals(other.ConfiguredTableId)
            && ConfiguredTableArn.ValueEquals(other.ConfiguredTableArn)
            && MembershipId.ValueEquals(other.MembershipId)
            && MembershipArn.ValueEquals(other.MembershipArn)
            && RoleArn.ValueEquals(other.RoleArn)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && AnalysisRuleTypes.ValueEquals(other.AnalysisRuleTypes)
            && CreateTime.ValueEquals(other.CreateTime)
            && UpdateTime.ValueEquals(other.UpdateTime)
            && ChildResources.ValueEquals(other.ChildResources)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Id);
        hash.AddValue(ConfiguredTableId);
        hash.AddValue(ConfiguredTableArn);
        hash.AddValue(MembershipId);
        hash.AddValue(MembershipArn);
        hash.AddValue(RoleArn);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(AnalysisRuleTypes);
        hash.AddValue(CreateTime);
        hash.AddValue(UpdateTime);
        hash.AddValue(ChildResources);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
