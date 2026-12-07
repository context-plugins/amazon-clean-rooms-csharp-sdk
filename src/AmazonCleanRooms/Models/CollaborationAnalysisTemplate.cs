using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record CollaborationAnalysisTemplate
{
    /// <summary>
    /// The identifier of the analysis template.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the analysis template.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier for the collaboration that the analysis templates belong to. Currently accepts collaboration ID.
    /// </summary>
    [JsonPropertyName("collaborationId")]
    public required string CollaborationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ARN for the analysis template’s associated collaboration.
    /// </summary>
    [JsonPropertyName("collaborationArn")]
    public required string CollaborationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the analysis template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The identifier used to reference members of the collaboration. Currently only supports Amazon Web Services account ID.
    /// </summary>
    [JsonPropertyName("creatorAccountId")]
    public required string CreatorAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The time that the analysis template within a collaboration was created.
    /// </summary>
    [JsonPropertyName("createTime")]
    public required string CreateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time that the analysis template in the collaboration was last updated.
    /// </summary>
    [JsonPropertyName("updateTime")]
    public required string UpdateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("schema")]
    public required AnalysisSchema Schema
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The format of the analysis template in the collaboration.
    /// </summary>
    [JsonPropertyName("format")]
    public required FormatCollaborationAnalysisTemplate Format
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public AnalysisSource? Source { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceMetadata")]
    public AnalysisSourceMetadata? SourceMetadata { get; init; }

    /// <summary>
    /// The analysis parameters that have been specified in the analysis template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("analysisParameters")]
    public IReadOnlyList<AnalysisParameter>? AnalysisParameters { get; init; }

    /// <summary>
    /// The validations that were performed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("validations")]
    public IReadOnlyList<AnalysisTemplateValidationStatusDetail>? Validations { get; init; }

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

    public virtual bool Equals(CollaborationAnalysisTemplate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Arn.ValueEquals(other.Arn)
            && CollaborationId.ValueEquals(other.CollaborationId)
            && CollaborationArn.ValueEquals(other.CollaborationArn)
            && Description.ValueEquals(other.Description)
            && CreatorAccountId.ValueEquals(other.CreatorAccountId)
            && Name.ValueEquals(other.Name)
            && CreateTime.ValueEquals(other.CreateTime)
            && UpdateTime.ValueEquals(other.UpdateTime)
            && Schema.ValueEquals(other.Schema)
            && Format.ValueEquals(other.Format)
            && Source.ValueEquals(other.Source)
            && SourceMetadata.ValueEquals(other.SourceMetadata)
            && AnalysisParameters.ValueEquals(other.AnalysisParameters)
            && Validations.ValueEquals(other.Validations)
            && ErrorMessageConfiguration.ValueEquals(other.ErrorMessageConfiguration)
            && SyntheticDataParameters.ValueEquals(other.SyntheticDataParameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Arn);
        hash.AddValue(CollaborationId);
        hash.AddValue(CollaborationArn);
        hash.AddValue(Description);
        hash.AddValue(CreatorAccountId);
        hash.AddValue(Name);
        hash.AddValue(CreateTime);
        hash.AddValue(UpdateTime);
        hash.AddValue(Schema);
        hash.AddValue(Format);
        hash.AddValue(Source);
        hash.AddValue(SourceMetadata);
        hash.AddValue(AnalysisParameters);
        hash.AddValue(Validations);
        hash.AddValue(ErrorMessageConfiguration);
        hash.AddValue(SyntheticDataParameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
