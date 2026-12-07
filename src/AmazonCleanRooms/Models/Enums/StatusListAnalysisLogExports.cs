using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusListAnalysisLogExports>))]
public sealed class StatusListAnalysisLogExports : OpenStringEnum<StatusListAnalysisLogExports>
{
    private StatusListAnalysisLogExports(string value) : base(value)
    {
    }

    public static readonly StatusListAnalysisLogExports InProgress = new("IN_PROGRESS");

    public static readonly StatusListAnalysisLogExports Success = new("SUCCESS");

    public static readonly StatusListAnalysisLogExports Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onSuccess,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Success => onSuccess(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onSuccess, Action onFailed, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Success) onSuccess();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
