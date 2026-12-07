using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record MembershipsConfiguredaudiencemodelassociationsRequest
{
    /// <summary>
    /// A unique identifier for the configured audience model that you want to associate.
    /// </summary>
    [JsonPropertyName("configuredAudienceModelArn")]
    public required string ConfiguredAudienceModelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the configured audience model association.
    /// </summary>
    [JsonPropertyName("configuredAudienceModelAssociationName")]
    public required string ConfiguredAudienceModelAssociationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When TRUE, indicates that the resource policy for the configured audience model resource being associated is configured for Clean Rooms to manage permissions related to the given collaboration. When FALSE, indicates that the configured audience model resource owner will manage permissions related to the given collaboration. Setting this to TRUE requires you to have permissions to create, update, and delete the resource policy for the cleanrooms-ml resource when you call the DeleteConfiguredAudienceModelAssociation resource. In addition, if you are the collaboration creator and specify TRUE, yo
    /// </summary>
    [JsonPropertyName("manageResourcePolicies")]
    public required bool ManageResourcePolicies { get; init; }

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
    /// A description of the configured audience model association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MembershipsConfiguredaudiencemodelassociationsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConfiguredAudienceModelArn.ValueEquals(other.ConfiguredAudienceModelArn)
            && ConfiguredAudienceModelAssociationName.ValueEquals(other.ConfiguredAudienceModelAssociationName)
            && ManageResourcePolicies.ValueEquals(other.ManageResourcePolicies)
            && Tags.ValueEquals(other.Tags)
            && Description.ValueEquals(other.Description)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConfiguredAudienceModelArn);
        hash.AddValue(ConfiguredAudienceModelAssociationName);
        hash.AddValue(ManageResourcePolicies);
        hash.AddValue(Tags);
        hash.AddValue(Description);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
