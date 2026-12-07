using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record AnalysisTemplateArtifacts
{
    [JsonPropertyName("entryPoint")]
    public required AnalysisTemplateArtifact EntryPoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Additional artifacts for the analysis template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalArtifacts")]
    public IReadOnlyList<AnalysisTemplateArtifact>? AdditionalArtifacts { get; init; }

    /// <summary>
    /// The role ARN for the analysis template artifacts.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AnalysisTemplateArtifacts? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EntryPoint.ValueEquals(other.EntryPoint)
            && AdditionalArtifacts.ValueEquals(other.AdditionalArtifacts)
            && RoleArn.ValueEquals(other.RoleArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EntryPoint);
        hash.AddValue(AdditionalArtifacts);
        hash.AddValue(RoleArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
