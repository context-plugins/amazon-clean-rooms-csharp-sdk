using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record IntermediateTableActiveVersion
{
    /// <summary>
    /// The unique identifier of the active version.
    /// </summary>
    [JsonPropertyName("versionId")]
    public required string VersionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the protected query that created this version.
    /// </summary>
    [JsonPropertyName("analysisId")]
    public required string AnalysisId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of analysis that created this version.
    /// </summary>
    [JsonPropertyName("analysisType")]
    public string AnalysisType { get; } = "QUERY";

    /// <summary>
    /// The Amazon Resource Name (ARN) of the KMS key used to encrypt this version's data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    /// <summary>
    /// The runtime parameters that were used when populating this version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyDictionary<string, string>? Parameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonPropertyName("inheritedConstraints")]
    public required IntermediateTableInheritedConstraints InheritedConstraints
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time when this version expires based on the retention period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expirationTime")]
    public string? ExpirationTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IntermediateTableActiveVersion? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VersionId.ValueEquals(other.VersionId)
            && AnalysisId.ValueEquals(other.AnalysisId)
            && AnalysisType.ValueEquals(other.AnalysisType)
            && KmsKeyArn.ValueEquals(other.KmsKeyArn)
            && Parameters.ValueEquals(other.Parameters)
            && InheritedConstraints.ValueEquals(other.InheritedConstraints)
            && ExpirationTime.ValueEquals(other.ExpirationTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VersionId);
        hash.AddValue(AnalysisId);
        hash.AddValue(AnalysisType);
        hash.AddValue(KmsKeyArn);
        hash.AddValue(Parameters);
        hash.AddValue(InheritedConstraints);
        hash.AddValue(ExpirationTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
