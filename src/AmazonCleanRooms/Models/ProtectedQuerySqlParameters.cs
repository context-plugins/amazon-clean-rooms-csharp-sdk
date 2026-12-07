using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record ProtectedQuerySqlParameters
{
    /// <summary>
    /// The query string to be submitted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryString")]
    public string? QueryString { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) associated with the analysis template within a collaboration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("analysisTemplateArn")]
    public string? AnalysisTemplateArn { get; init; }

    /// <summary>
    /// The protected query SQL parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyDictionary<string, string>? Parameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProtectedQuerySqlParameters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QueryString.ValueEquals(other.QueryString)
            && AnalysisTemplateArn.ValueEquals(other.AnalysisTemplateArn)
            && Parameters.ValueEquals(other.Parameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QueryString);
        hash.AddValue(AnalysisTemplateArn);
        hash.AddValue(Parameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
