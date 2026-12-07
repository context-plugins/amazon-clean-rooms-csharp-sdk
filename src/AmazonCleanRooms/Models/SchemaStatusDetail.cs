using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record SchemaStatusDetail
{
    /// <summary>
    /// The status of the schema, indicating if it is ready to query.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusSchemaStatusDetail Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reasons why the schema status is set to its current state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reasons")]
    public IReadOnlyList<SchemaStatusReason>? Reasons { get; init; }

    /// <summary>
    /// The analysis rule type for which the schema status has been evaluated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("analysisRuleType")]
    public AnalysisRuleTypeSchemaStatusDetail? AnalysisRuleType { get; init; }

    /// <summary>
    /// The configuration details of the schema analysis rule for the given type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configurations")]
    public IReadOnlyList<ConfigurationEnum>? Configurations { get; init; }

    /// <summary>
    /// The type of analysis that can be performed on the schema. A schema can have an analysisType of DIRECT_ANALYSIS, ADDITIONAL_ANALYSIS_FOR_AUDIENCE_GENERATION, or both.
    /// </summary>
    [JsonPropertyName("analysisType")]
    public required AnalysisType AnalysisType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SchemaStatusDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && Reasons.ValueEquals(other.Reasons)
            && AnalysisRuleType.ValueEquals(other.AnalysisRuleType)
            && Configurations.ValueEquals(other.Configurations)
            && AnalysisType.ValueEquals(other.AnalysisType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(Reasons);
        hash.AddValue(AnalysisRuleType);
        hash.AddValue(Configurations);
        hash.AddValue(AnalysisType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
