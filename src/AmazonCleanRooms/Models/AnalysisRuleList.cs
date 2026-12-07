using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record AnalysisRuleList
{
    /// <summary>
    /// Columns that can be used to join a configured table with the table of the member who can query and other members' configured tables.
    /// </summary>
    [JsonPropertyName("joinColumns")]
    public required IReadOnlyList<string> JoinColumns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The logical operators (if any) that are to be used in an INNER JOIN match condition. Default is AND.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedJoinOperators")]
    public IReadOnlyList<string>? AllowedJoinOperators { get; init; }

    /// <summary>
    /// Columns that can be listed in the output.
    /// </summary>
    [JsonPropertyName("listColumns")]
    public required IReadOnlyList<string> ListColumns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An indicator as to whether additional analyses (such as Clean Rooms ML) can be applied to the output of the direct query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalAnalyses")]
    public AdditionalAnalyses? AdditionalAnalyses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AnalysisRuleList? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JoinColumns.ValueEquals(other.JoinColumns)
            && AllowedJoinOperators.ValueEquals(other.AllowedJoinOperators)
            && ListColumns.ValueEquals(other.ListColumns)
            && AdditionalAnalyses.ValueEquals(other.AdditionalAnalyses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JoinColumns);
        hash.AddValue(AllowedJoinOperators);
        hash.AddValue(ListColumns);
        hash.AddValue(AdditionalAnalyses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
