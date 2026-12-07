using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record IntermediateTable
{
    /// <summary>
    /// The unique identifier of the intermediate table.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the intermediate table.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the intermediate table.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the intermediate table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the membership that contains the intermediate table.
    /// </summary>
    [JsonPropertyName("membershipArn")]
    public required string MembershipArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the membership that contains the intermediate table.
    /// </summary>
    [JsonPropertyName("membershipId")]
    public required string MembershipId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the collaboration that contains the intermediate table.
    /// </summary>
    [JsonPropertyName("collaborationArn")]
    public required string CollaborationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the collaboration that contains the intermediate table.
    /// </summary>
    [JsonPropertyName("collaborationId")]
    public required string CollaborationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The child resources that depend on this intermediate table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("childResources")]
    public IReadOnlyList<ChildResource>? ChildResources { get; init; }

    /// <summary>
    /// The time the intermediate table was created.
    /// </summary>
    [JsonPropertyName("createTime")]
    public required string CreateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time the intermediate table was last updated.
    /// </summary>
    [JsonPropertyName("updateTime")]
    public required string UpdateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the intermediate table.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAwsCleanRoomsServiceIntermediatetablesApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reason for the current status of the intermediate table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the KMS key used to encrypt the intermediate table data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("populationAnalysisConfiguration")]
    public required PopulationAnalysisConfiguration PopulationAnalysisConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of days that populated data is retained before expiring.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retentionInDays")]
    public int? RetentionInDays { get; init; }

    /// <summary>
    /// The list of base tables that this intermediate table depends on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tableDependencies")]
    public IReadOnlyList<IntermediateTableDependency>? TableDependencies { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("intermediateTableVersion")]
    public IntermediateTableActiveVersion? IntermediateTableVersion { get; init; }

    /// <summary>
    /// The types of analysis rules associated with the intermediate table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("analysisRuleTypes")]
    public IReadOnlyList<AnalysisRuleTypeWithoutAggregation>? AnalysisRuleTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schema")]
    public IntermediateTableSchema? Schema { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IntermediateTable? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Arn.ValueEquals(other.Arn)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && MembershipArn.ValueEquals(other.MembershipArn)
            && MembershipId.ValueEquals(other.MembershipId)
            && CollaborationArn.ValueEquals(other.CollaborationArn)
            && CollaborationId.ValueEquals(other.CollaborationId)
            && ChildResources.ValueEquals(other.ChildResources)
            && CreateTime.ValueEquals(other.CreateTime)
            && UpdateTime.ValueEquals(other.UpdateTime)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && KmsKeyArn.ValueEquals(other.KmsKeyArn)
            && PopulationAnalysisConfiguration.ValueEquals(other.PopulationAnalysisConfiguration)
            && RetentionInDays.ValueEquals(other.RetentionInDays)
            && TableDependencies.ValueEquals(other.TableDependencies)
            && IntermediateTableVersion.ValueEquals(other.IntermediateTableVersion)
            && AnalysisRuleTypes.ValueEquals(other.AnalysisRuleTypes)
            && Schema.ValueEquals(other.Schema)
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
        hash.AddValue(MembershipArn);
        hash.AddValue(MembershipId);
        hash.AddValue(CollaborationArn);
        hash.AddValue(CollaborationId);
        hash.AddValue(ChildResources);
        hash.AddValue(CreateTime);
        hash.AddValue(UpdateTime);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(KmsKeyArn);
        hash.AddValue(PopulationAnalysisConfiguration);
        hash.AddValue(RetentionInDays);
        hash.AddValue(TableDependencies);
        hash.AddValue(IntermediateTableVersion);
        hash.AddValue(AnalysisRuleTypes);
        hash.AddValue(Schema);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
