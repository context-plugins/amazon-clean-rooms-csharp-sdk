using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusListCollaborationChangeRequests>))]
public sealed class StatusListCollaborationChangeRequests : OpenStringEnum<StatusListCollaborationChangeRequests>
{
    private StatusListCollaborationChangeRequests(string value) : base(value)
    {
    }

    public static readonly StatusListCollaborationChangeRequests Pending = new("PENDING");

    public static readonly StatusListCollaborationChangeRequests Approved = new("APPROVED");

    public static readonly StatusListCollaborationChangeRequests Cancelled = new("CANCELLED");

    public static readonly StatusListCollaborationChangeRequests Denied = new("DENIED");

    public static readonly StatusListCollaborationChangeRequests Committed = new("COMMITTED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onApproved,
        Func<TResult> onCancelled,
        Func<TResult> onDenied,
        Func<TResult> onCommitted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Approved => onApproved(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Denied => onDenied(),
            _ when this == Committed => onCommitted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onApproved,
        Action onCancelled,
        Action onDenied,
        Action onCommitted,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Approved) onApproved();
        else if (this == Cancelled) onCancelled();
        else if (this == Denied) onDenied();
        else if (this == Committed) onCommitted();
        else otherwise(Value);
    }
}
