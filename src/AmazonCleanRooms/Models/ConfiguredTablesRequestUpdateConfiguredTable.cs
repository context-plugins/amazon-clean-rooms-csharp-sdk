using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record ConfiguredTablesRequestUpdateConfiguredTable
{
    /// <summary>
    /// A new name for the configured table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// A new description for the configured table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tableReference")]
    public TableReference? TableReference { get; init; }

    /// <summary>
    /// The columns of the underlying table that can be used by collaborations or analysis rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedColumns")]
    public IReadOnlyList<string>? AllowedColumns { get; init; }

    /// <summary>
    /// The analysis method for the configured table. DIRECT_QUERY allows SQL queries to be run directly on this table. DIRECT_JOB allows PySpark jobs to be run directly on this table. MULTIPLE allows both SQL queries and PySpark jobs to be run directly on this table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("analysisMethod")]
    public AnalysisMethod? AnalysisMethod { get; init; }

    /// <summary>
    /// The selected analysis methods for the table configuration update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selectedAnalysisMethods")]
    public IReadOnlyList<SelectedAnalysisMethod>? SelectedAnalysisMethods { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConfiguredTablesRequestUpdateConfiguredTable? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && TableReference.ValueEquals(other.TableReference)
            && AllowedColumns.ValueEquals(other.AllowedColumns)
            && AnalysisMethod.ValueEquals(other.AnalysisMethod)
            && SelectedAnalysisMethods.ValueEquals(other.SelectedAnalysisMethods)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(TableReference);
        hash.AddValue(AllowedColumns);
        hash.AddValue(AnalysisMethod);
        hash.AddValue(SelectedAnalysisMethods);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
