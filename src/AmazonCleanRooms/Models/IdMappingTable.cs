using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record IdMappingTable
{
    /// <summary>
    /// The unique identifier of the ID mapping table.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the ID mapping table.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("inputReferenceConfig")]
    public required IdMappingTableInputReferenceConfig InputReferenceConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the membership resource for the ID mapping table.
    /// </summary>
    [JsonPropertyName("membershipId")]
    public required string MembershipId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the membership resource for the ID mapping table.
    /// </summary>
    [JsonPropertyName("membershipArn")]
    public required string MembershipArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the collaboration that contains this ID mapping table.
    /// </summary>
    [JsonPropertyName("collaborationId")]
    public required string CollaborationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the collaboration that contains this ID mapping table.
    /// </summary>
    [JsonPropertyName("collaborationArn")]
    public required string CollaborationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the ID mapping table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The name of the ID mapping table.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time at which the ID mapping table was created.
    /// </summary>
    [JsonPropertyName("createTime")]
    public required string CreateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The most recent time at which the ID mapping table was updated.
    /// </summary>
    [JsonPropertyName("updateTime")]
    public required string UpdateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("inputReferenceProperties")]
    public required IdMappingTableInputReferenceProperties InputReferenceProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon Web Services KMS key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    /// <summary>
    /// The child resources that depend on this ID mapping table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("childResources")]
    public IReadOnlyList<ChildResource>? ChildResources { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IdMappingTable? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Arn.ValueEquals(other.Arn)
            && InputReferenceConfig.ValueEquals(other.InputReferenceConfig)
            && MembershipId.ValueEquals(other.MembershipId)
            && MembershipArn.ValueEquals(other.MembershipArn)
            && CollaborationId.ValueEquals(other.CollaborationId)
            && CollaborationArn.ValueEquals(other.CollaborationArn)
            && Description.ValueEquals(other.Description)
            && Name.ValueEquals(other.Name)
            && CreateTime.ValueEquals(other.CreateTime)
            && UpdateTime.ValueEquals(other.UpdateTime)
            && InputReferenceProperties.ValueEquals(other.InputReferenceProperties)
            && KmsKeyArn.ValueEquals(other.KmsKeyArn)
            && ChildResources.ValueEquals(other.ChildResources)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Arn);
        hash.AddValue(InputReferenceConfig);
        hash.AddValue(MembershipId);
        hash.AddValue(MembershipArn);
        hash.AddValue(CollaborationId);
        hash.AddValue(CollaborationArn);
        hash.AddValue(Description);
        hash.AddValue(Name);
        hash.AddValue(CreateTime);
        hash.AddValue(UpdateTime);
        hash.AddValue(InputReferenceProperties);
        hash.AddValue(KmsKeyArn);
        hash.AddValue(ChildResources);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
