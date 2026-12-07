using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The status of the protected job.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsCleanRoomsServiceProtectedjobsApi>))]
public sealed class StatusAwsCleanRoomsServiceProtectedjobsApi : OpenStringEnum<StatusAwsCleanRoomsServiceProtectedjobsApi>
{
    private StatusAwsCleanRoomsServiceProtectedjobsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsCleanRoomsServiceProtectedjobsApi Submitted = new("SUBMITTED");

    public static readonly StatusAwsCleanRoomsServiceProtectedjobsApi Started = new("STARTED");

    public static readonly StatusAwsCleanRoomsServiceProtectedjobsApi Cancelled = new("CANCELLED");

    public static readonly StatusAwsCleanRoomsServiceProtectedjobsApi Cancelling = new("CANCELLING");

    public static readonly StatusAwsCleanRoomsServiceProtectedjobsApi Failed = new("FAILED");

    public static readonly StatusAwsCleanRoomsServiceProtectedjobsApi Success = new("SUCCESS");

    public TResult Match<TResult>(Func<TResult> onSubmitted,
        Func<TResult> onStarted,
        Func<TResult> onCancelled,
        Func<TResult> onCancelling,
        Func<TResult> onFailed,
        Func<TResult> onSuccess,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Submitted => onSubmitted(),
            _ when this == Started => onStarted(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Cancelling => onCancelling(),
            _ when this == Failed => onFailed(),
            _ when this == Success => onSuccess(),
            _ => otherwise(Value)
        };

    public void Match(Action onSubmitted,
        Action onStarted,
        Action onCancelled,
        Action onCancelling,
        Action onFailed,
        Action onSuccess,
        Action<string> otherwise)
    {
        if (this == Submitted) onSubmitted();
        else if (this == Started) onStarted();
        else if (this == Cancelled) onCancelled();
        else if (this == Cancelling) onCancelling();
        else if (this == Failed) onFailed();
        else if (this == Success) onSuccess();
        else otherwise(Value);
    }
}
