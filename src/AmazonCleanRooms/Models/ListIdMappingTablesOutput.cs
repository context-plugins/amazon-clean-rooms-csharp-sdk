using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record ListIdMappingTablesOutput
{
    /// <summary>
    /// The summary information of the ID mapping tables that you requested.
    /// </summary>
    [JsonPropertyName("idMappingTableSummaries")]
    public required IReadOnlyList<IdMappingTableSummary> IdMappingTableSummaries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The token value provided to access the next page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListIdMappingTablesOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IdMappingTableSummaries.ValueEquals(other.IdMappingTableSummaries)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IdMappingTableSummaries);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
