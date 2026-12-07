using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record ProtectedJobOutput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3")]
    public ProtectedJobS3Output? S3 { get; init; }

    /// <summary>
    /// The list of member Amazon Web Services account(s) that received the results of the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memberList")]
    public IReadOnlyList<ProtectedJobSingleMemberOutput>? MemberList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProtectedJobOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return S3.ValueEquals(other.S3)
            && MemberList.ValueEquals(other.MemberList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(S3);
        hash.AddValue(MemberList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
