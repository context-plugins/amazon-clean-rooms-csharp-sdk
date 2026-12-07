using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record CollaborationsBatchSchemaAnalysisRuleRequest
{
    /// <summary>
    /// The information that's necessary to retrieve a schema analysis rule.
    /// </summary>
    [JsonPropertyName("schemaAnalysisRuleRequests")]
    public required IReadOnlyList<SchemaAnalysisRuleRequest> SchemaAnalysisRuleRequests
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CollaborationsBatchSchemaAnalysisRuleRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SchemaAnalysisRuleRequests.ValueEquals(other.SchemaAnalysisRuleRequests)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SchemaAnalysisRuleRequests);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
