using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record AnalysisTemplateValidationStatusDetail
{
    /// <summary>
    /// The type of validation that was performed.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "DIFFERENTIAL_PRIVACY";

    /// <summary>
    /// The status of the validation.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAwsCleanRoomsServiceAnalysistemplatesApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reasons for the validation results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reasons")]
    public IReadOnlyList<AnalysisTemplateValidationStatusReason>? Reasons { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AnalysisTemplateValidationStatusDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && Status.ValueEquals(other.Status)
            && Reasons.ValueEquals(other.Reasons)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(Status);
        hash.AddValue(Reasons);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
