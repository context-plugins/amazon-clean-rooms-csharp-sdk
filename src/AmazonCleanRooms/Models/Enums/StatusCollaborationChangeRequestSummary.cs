using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The current status of the change request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCollaborationChangeRequestSummary>))]
public sealed class StatusCollaborationChangeRequestSummary : OpenStringEnum<StatusCollaborationChangeRequestSummary>
{
    private StatusCollaborationChangeRequestSummary(string value) : base(value)
    {
    }

    public static readonly StatusCollaborationChangeRequestSummary Pending = new("PENDING");

    public static readonly StatusCollaborationChangeRequestSummary Approved = new("APPROVED");

    public static readonly StatusCollaborationChangeRequestSummary Cancelled = new("CANCELLED");

    public static readonly StatusCollaborationChangeRequestSummary Denied = new("DENIED");

    public static readonly StatusCollaborationChangeRequestSummary Committed = new("COMMITTED");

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
