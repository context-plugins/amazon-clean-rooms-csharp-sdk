using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record Schema
{
    /// <summary>
    /// The columns for the relation that this schema represents.
    /// </summary>
    [JsonPropertyName("columns")]
    public required IReadOnlyList<Column> Columns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The partition keys for the dataset underlying this schema.
    /// </summary>
    [JsonPropertyName("partitionKeys")]
    public required IReadOnlyList<Column> PartitionKeys
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The analysis rule types that are associated with the schema. Currently, only one entry is present.
    /// </summary>
    [JsonPropertyName("analysisRuleTypes")]
    public required IReadOnlyList<AnalysisRuleTypeAwsCleanRoomsServiceOperationsApi> AnalysisRuleTypes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The analysis method for the schema. DIRECT_QUERY allows SQL queries to be run directly on this table. DIRECT_JOB allows PySpark jobs to be run directly on this table. MULTIPLE allows both SQL queries and PySpark jobs to be run directly on this table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("analysisMethod")]
    public AnalysisMethodAwsCleanRoomsServiceOperationsApi? AnalysisMethod { get; init; }

    /// <summary>
    /// The selected analysis methods for the schema.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selectedAnalysisMethods")]
    public IReadOnlyList<SelectedAnalysisMethod>? SelectedAnalysisMethods { get; init; }

    /// <summary>
    /// The unique account ID for the Amazon Web Services account that owns the schema.
    /// </summary>
    [JsonPropertyName("creatorAccountId")]
    public required string CreatorAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A name for the schema. The schema relation is referred to by this name when queried by a protected query.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ID for the collaboration that the schema belongs to.
    /// </summary>
    [JsonPropertyName("collaborationId")]
    public required string CollaborationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique Amazon Resource Name (ARN) for the collaboration that the schema belongs to.
    /// </summary>
    [JsonPropertyName("collaborationArn")]
    public required string CollaborationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description for the schema.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time at which the schema was created.
    /// </summary>
    [JsonPropertyName("createTime")]
    public required string CreateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The most recent time at which the schema was updated.
    /// </summary>
    [JsonPropertyName("updateTime")]
    public required string UpdateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of schema.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeSchema Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Details about the status of the schema. Currently, only one entry is present.
    /// </summary>
    [JsonPropertyName("schemaStatusDetails")]
    public required IReadOnlyList<SchemaStatusDetail> SchemaStatusDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the schema resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceArn")]
    public string? ResourceArn { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schemaTypeProperties")]
    public SchemaTypeProperties? SchemaTypeProperties { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Schema? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Columns.ValueEquals(other.Columns)
            && PartitionKeys.ValueEquals(other.PartitionKeys)
            && AnalysisRuleTypes.ValueEquals(other.AnalysisRuleTypes)
            && AnalysisMethod.ValueEquals(other.AnalysisMethod)
            && SelectedAnalysisMethods.ValueEquals(other.SelectedAnalysisMethods)
            && CreatorAccountId.ValueEquals(other.CreatorAccountId)
            && Name.ValueEquals(other.Name)
            && CollaborationId.ValueEquals(other.CollaborationId)
            && CollaborationArn.ValueEquals(other.CollaborationArn)
            && Description.ValueEquals(other.Description)
            && CreateTime.ValueEquals(other.CreateTime)
            && UpdateTime.ValueEquals(other.UpdateTime)
            && Type.ValueEquals(other.Type)
            && SchemaStatusDetails.ValueEquals(other.SchemaStatusDetails)
            && ResourceArn.ValueEquals(other.ResourceArn)
            && SchemaTypeProperties.ValueEquals(other.SchemaTypeProperties)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Columns);
        hash.AddValue(PartitionKeys);
        hash.AddValue(AnalysisRuleTypes);
        hash.AddValue(AnalysisMethod);
        hash.AddValue(SelectedAnalysisMethods);
        hash.AddValue(CreatorAccountId);
        hash.AddValue(Name);
        hash.AddValue(CollaborationId);
        hash.AddValue(CollaborationArn);
        hash.AddValue(Description);
        hash.AddValue(CreateTime);
        hash.AddValue(UpdateTime);
        hash.AddValue(Type);
        hash.AddValue(SchemaStatusDetails);
        hash.AddValue(ResourceArn);
        hash.AddValue(SchemaTypeProperties);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
