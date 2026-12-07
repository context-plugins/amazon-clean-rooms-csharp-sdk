using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The action to perform on the change request. Valid values include APPROVE (approve the change), DENY (reject the change), CANCEL (cancel the request), and COMMIT (commit after the request is approved). For change requests without automatic approval, a member in the collaboration can manually APPROVE or DENY a change request. The collaboration owner can manually CANCEL or COMMIT a change request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionEnum>))]
public sealed class ActionEnum : OpenStringEnum<ActionEnum>
{
    private ActionEnum(string value) : base(value)
    {
    }

    public static readonly ActionEnum Approve = new("APPROVE");

    public static readonly ActionEnum Deny = new("DENY");

    public static readonly ActionEnum Cancel = new("CANCEL");

    public static readonly ActionEnum Commit = new("COMMIT");

    public TResult Match<TResult>(Func<TResult> onApprove,
        Func<TResult> onDeny,
        Func<TResult> onCancel,
        Func<TResult> onCommit,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Approve => onApprove(),
            _ when this == Deny => onDeny(),
            _ when this == Cancel => onCancel(),
            _ when this == Commit => onCommit(),
            _ => otherwise(Value)
        };

    public void Match(Action onApprove, Action onDeny, Action onCancel, Action onCommit, Action<string> otherwise)
    {
        if (this == Approve) onApprove();
        else if (this == Deny) onDeny();
        else if (this == Cancel) onCancel();
        else if (this == Commit) onCommit();
        else otherwise(Value);
    }
}
