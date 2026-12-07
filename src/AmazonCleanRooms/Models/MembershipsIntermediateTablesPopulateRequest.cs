using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record MembershipsIntermediateTablesPopulateRequest
{
    /// <summary>
    /// The runtime parameter values that override the defaults in the stored query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyDictionary<string, string>? Parameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("computeConfiguration")]
    public IntermediateTableComputeConfiguration? ComputeConfiguration { get; init; }

    /// <summary>
    /// The account ID of the member that pays for the analysis compute costs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("analysisPayerAccountId")]
    public string? AnalysisPayerAccountId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MembershipsIntermediateTablesPopulateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Parameters.ValueEquals(other.Parameters)
            && ComputeConfiguration.ValueEquals(other.ComputeConfiguration)
            && AnalysisPayerAccountId.ValueEquals(other.AnalysisPayerAccountId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Parameters);
        hash.AddValue(ComputeConfiguration);
        hash.AddValue(AnalysisPayerAccountId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
