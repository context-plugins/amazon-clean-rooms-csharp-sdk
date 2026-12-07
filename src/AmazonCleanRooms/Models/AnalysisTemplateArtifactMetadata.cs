using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record AnalysisTemplateArtifactMetadata
{
    [JsonPropertyName("entryPointHash")]
    public required Hash EntryPointHash
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Additional artifact hashes for the analysis template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalArtifactHashes")]
    public IReadOnlyList<Hash>? AdditionalArtifactHashes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AnalysisTemplateArtifactMetadata? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EntryPointHash.ValueEquals(other.EntryPointHash)
            && AdditionalArtifactHashes.ValueEquals(other.AdditionalArtifactHashes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EntryPointHash);
        hash.AddValue(AdditionalArtifactHashes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
