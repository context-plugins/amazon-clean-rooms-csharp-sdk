using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record SchemaSummary
{
    /// <summary>
    /// The name for the schema object.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of schema object.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeSchemaSummary Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The time the schema object was created.
    /// </summary>
    [JsonPropertyName("createTime")]
    public required string CreateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time the schema object was last updated.
    /// </summary>
    [JsonPropertyName("updateTime")]
    public required string UpdateTime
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
    /// The unique ARN for the collaboration that the schema belongs to.
    /// </summary>
    [JsonPropertyName("collaborationArn")]
    public required string CollaborationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The types of analysis rules that are associated with this schema object.
    /// </summary>
    [JsonPropertyName("analysisRuleTypes")]
    public required IReadOnlyList<AnalysisRuleTypeAwsCleanRoomsServiceOperationsApi> AnalysisRuleTypes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The analysis method for the associated schema. DIRECT_QUERY allows SQL queries to be run directly on this table. DIRECT_JOB allows PySpark jobs to be run directly on this table. MULTIPLE allows both SQL queries and PySpark jobs to be run directly on this table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("analysisMethod")]
    public AnalysisMethodSchemaSummary? AnalysisMethod { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the schema summary resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceArn")]
    public string? ResourceArn { get; init; }

    /// <summary>
    /// The selected analysis methods for the schema.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selectedAnalysisMethods")]
    public IReadOnlyList<SelectedAnalysisMethod>? SelectedAnalysisMethods { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SchemaSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && CreatorAccountId.ValueEquals(other.CreatorAccountId)
            && CreateTime.ValueEquals(other.CreateTime)
            && UpdateTime.ValueEquals(other.UpdateTime)
            && CollaborationId.ValueEquals(other.CollaborationId)
            && CollaborationArn.ValueEquals(other.CollaborationArn)
            && AnalysisRuleTypes.ValueEquals(other.AnalysisRuleTypes)
            && AnalysisMethod.ValueEquals(other.AnalysisMethod)
            && ResourceArn.ValueEquals(other.ResourceArn)
            && SelectedAnalysisMethods.ValueEquals(other.SelectedAnalysisMethods)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Type);
        hash.AddValue(CreatorAccountId);
        hash.AddValue(CreateTime);
        hash.AddValue(UpdateTime);
        hash.AddValue(CollaborationId);
        hash.AddValue(CollaborationArn);
        hash.AddValue(AnalysisRuleTypes);
        hash.AddValue(AnalysisMethod);
        hash.AddValue(ResourceArn);
        hash.AddValue(SelectedAnalysisMethods);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
