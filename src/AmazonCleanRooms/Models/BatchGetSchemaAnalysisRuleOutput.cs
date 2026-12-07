using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record BatchGetSchemaAnalysisRuleOutput
{
    /// <summary>
    /// The retrieved list of analysis rules.
    /// </summary>
    [JsonPropertyName("analysisRules")]
    public required IReadOnlyList<AnalysisRuleAwsCleanRoomsServiceOperationsApi> AnalysisRules
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Error reasons for schemas that could not be retrieved. One error is returned for every schema that could not be retrieved.
    /// </summary>
    [JsonPropertyName("errors")]
    public required IReadOnlyList<BatchGetSchemaAnalysisRuleError> Errors
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetSchemaAnalysisRuleOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AnalysisRules.ValueEquals(other.AnalysisRules)
            && Errors.ValueEquals(other.Errors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AnalysisRules);
        hash.AddValue(Errors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
