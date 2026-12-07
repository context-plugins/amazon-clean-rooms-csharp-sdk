using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record MembershipsAnalysistemplatesRequest
{
    /// <summary>
    /// The description of the analysis template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The name of the analysis template.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The format of the analysis template.
    /// </summary>
    [JsonPropertyName("format")]
    public required Format Format
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("source")]
    public required AnalysisSource Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional label that you can assign to a resource when you create it. Each tag consists of a key and an optional value, both of which you define. When you use tagging, you can also use tag-based access control in IAM policies to control access to this resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The parameters of the analysis template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("analysisParameters")]
    public IReadOnlyList<AnalysisParameter>? AnalysisParameters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schema")]
    public AnalysisSchema? Schema { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessageConfiguration")]
    public ErrorMessageConfiguration? ErrorMessageConfiguration { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("syntheticDataParameters")]
    public SyntheticDataParameters? SyntheticDataParameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MembershipsAnalysistemplatesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && Name.ValueEquals(other.Name)
            && Format.ValueEquals(other.Format)
            && Source.ValueEquals(other.Source)
            && Tags.ValueEquals(other.Tags)
            && AnalysisParameters.ValueEquals(other.AnalysisParameters)
            && Schema.ValueEquals(other.Schema)
            && ErrorMessageConfiguration.ValueEquals(other.ErrorMessageConfiguration)
            && SyntheticDataParameters.ValueEquals(other.SyntheticDataParameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(Name);
        hash.AddValue(Format);
        hash.AddValue(Source);
        hash.AddValue(Tags);
        hash.AddValue(AnalysisParameters);
        hash.AddValue(Schema);
        hash.AddValue(ErrorMessageConfiguration);
        hash.AddValue(SyntheticDataParameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
