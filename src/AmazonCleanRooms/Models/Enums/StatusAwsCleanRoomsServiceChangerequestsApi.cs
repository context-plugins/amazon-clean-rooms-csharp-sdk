using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The approval status of a member's vote on the change request. Valid values are PENDING (if they haven't voted), APPROVED, or DENIED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsCleanRoomsServiceChangerequestsApi>))]
public sealed class StatusAwsCleanRoomsServiceChangerequestsApi : OpenStringEnum<StatusAwsCleanRoomsServiceChangerequestsApi>
{
    private StatusAwsCleanRoomsServiceChangerequestsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsCleanRoomsServiceChangerequestsApi Approved = new("APPROVED");

    public static readonly StatusAwsCleanRoomsServiceChangerequestsApi Denied = new("DENIED");

    public static readonly StatusAwsCleanRoomsServiceChangerequestsApi Pending = new("PENDING");

    public TResult Match<TResult>(Func<TResult> onApproved,
        Func<TResult> onDenied,
        Func<TResult> onPending,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Approved => onApproved(),
            _ when this == Denied => onDenied(),
            _ when this == Pending => onPending(),
            _ => otherwise(Value)
        };

    public void Match(Action onApproved, Action onDenied, Action onPending, Action<string> otherwise)
    {
        if (this == Approved) onApproved();
        else if (this == Denied) onDenied();
        else if (this == Pending) onPending();
        else otherwise(Value);
    }
}
