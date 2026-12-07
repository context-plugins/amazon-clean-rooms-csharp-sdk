using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record ProtectedQueryOutput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3")]
    public ProtectedQueryS3Output? S3 { get; init; }

    /// <summary>
    /// The list of member Amazon Web Services account(s) that received the results of the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memberList")]
    public IReadOnlyList<ProtectedQuerySingleMemberOutput>? MemberList { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("distribute")]
    public ProtectedQueryDistributeOutput? Distribute { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProtectedQueryOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return S3.ValueEquals(other.S3)
            && MemberList.ValueEquals(other.MemberList)
            && Distribute.ValueEquals(other.Distribute)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(S3);
        hash.AddValue(MemberList);
        hash.AddValue(Distribute);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
