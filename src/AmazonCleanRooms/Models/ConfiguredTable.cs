using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record ConfiguredTable
{
    /// <summary>
    /// The unique ID for the configured table.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ARN for the configured table.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A name for the configured table.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description for the configured table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("tableReference")]
    public required TableReference TableReference
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Type of the Configured Table DataSource, example: Glue, Snowflake, Athena, Databricks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tableType")]
    public TableType? TableType { get; init; }

    /// <summary>
    /// The time the configured table was created.
    /// </summary>
    [JsonPropertyName("createTime")]
    public required string CreateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time the configured table was last updated
    /// </summary>
    [JsonPropertyName("updateTime")]
    public required string UpdateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The types of analysis rules associated with this configured table. Currently, only one analysis rule may be associated with a configured table.
    /// </summary>
    [JsonPropertyName("analysisRuleTypes")]
    public required IReadOnlyList<AnalysisRuleTypeVariantUrhsjb> AnalysisRuleTypes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The analysis method for the configured table. DIRECT_QUERY allows SQL queries to be run directly on this table. DIRECT_JOB allows PySpark jobs to be run directly on this table. MULTIPLE allows both SQL queries and PySpark jobs to be run directly on this table.
    /// </summary>
    [JsonPropertyName("analysisMethod")]
    public required AnalysisMethod AnalysisMethod
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The columns within the underlying Glue table that can be used within collaborations.
    /// </summary>
    [JsonPropertyName("allowedColumns")]
    public required IReadOnlyList<string> AllowedColumns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The selected analysis methods for the configured table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selectedAnalysisMethods")]
    public IReadOnlyList<SelectedAnalysisMethod>? SelectedAnalysisMethods { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConfiguredTable? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Arn.ValueEquals(other.Arn)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && TableReference.ValueEquals(other.TableReference)
            && TableType.ValueEquals(other.TableType)
            && CreateTime.ValueEquals(other.CreateTime)
            && UpdateTime.ValueEquals(other.UpdateTime)
            && AnalysisRuleTypes.ValueEquals(other.AnalysisRuleTypes)
            && AnalysisMethod.ValueEquals(other.AnalysisMethod)
            && AllowedColumns.ValueEquals(other.AllowedColumns)
            && SelectedAnalysisMethods.ValueEquals(other.SelectedAnalysisMethods)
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
        hash.AddValue(TableReference);
        hash.AddValue(TableType);
        hash.AddValue(CreateTime);
        hash.AddValue(UpdateTime);
        hash.AddValue(AnalysisRuleTypes);
        hash.AddValue(AnalysisMethod);
        hash.AddValue(AllowedColumns);
        hash.AddValue(SelectedAnalysisMethods);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
