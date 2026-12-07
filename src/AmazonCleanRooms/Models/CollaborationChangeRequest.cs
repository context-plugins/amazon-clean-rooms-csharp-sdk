using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record CollaborationChangeRequest
{
    /// <summary>
    /// The unique identifier for the change request.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier for the collaboration being modified.
    /// </summary>
    [JsonPropertyName("collaborationId")]
    public required string CollaborationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time when the change request was created.
    /// </summary>
    [JsonPropertyName("createTime")]
    public required string CreateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time when the change request was last updated.
    /// </summary>
    [JsonPropertyName("updateTime")]
    public required string UpdateTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current status of the change request. Valid values are PENDING, APPROVED, DENIED, COMMITTED, and CANCELLED.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusCollaborationChangeRequest Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether the change request was automatically approved based on the collaboration's auto-approval settings.
    /// </summary>
    [JsonPropertyName("isAutoApproved")]
    public required bool IsAutoApproved { get; init; }

    /// <summary>
    /// The list of changes specified in this change request.
    /// </summary>
    [JsonPropertyName("changes")]
    public required IReadOnlyList<Change> Changes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of approval details from collaboration members, including approval status and multi-party approval workflow information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvals")]
    public IReadOnlyDictionary<string, ApprovalStatusDetails>? Approvals
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CollaborationChangeRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && CollaborationId.ValueEquals(other.CollaborationId)
            && CreateTime.ValueEquals(other.CreateTime)
            && UpdateTime.ValueEquals(other.UpdateTime)
            && Status.ValueEquals(other.Status)
            && IsAutoApproved.ValueEquals(other.IsAutoApproved)
            && Changes.ValueEquals(other.Changes)
            && Approvals.ValueEquals(other.Approvals)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(CollaborationId);
        hash.AddValue(CreateTime);
        hash.AddValue(UpdateTime);
        hash.AddValue(Status);
        hash.AddValue(IsAutoApproved);
        hash.AddValue(Changes);
        hash.AddValue(Approvals);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
