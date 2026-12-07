using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The status of the validation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsCleanRoomsServiceAnalysistemplatesApi>))]
public sealed class StatusAwsCleanRoomsServiceAnalysistemplatesApi : OpenStringEnum<StatusAwsCleanRoomsServiceAnalysistemplatesApi>
{
    private StatusAwsCleanRoomsServiceAnalysistemplatesApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsCleanRoomsServiceAnalysistemplatesApi Valid = new("VALID");

    public static readonly StatusAwsCleanRoomsServiceAnalysistemplatesApi Invalid = new("INVALID");

    public static readonly StatusAwsCleanRoomsServiceAnalysistemplatesApi UnableToValidate = new("UNABLE_TO_VALIDATE");

    public TResult Match<TResult>(Func<TResult> onValid,
        Func<TResult> onInvalid,
        Func<TResult> onUnableToValidate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Valid => onValid(),
            _ when this == Invalid => onInvalid(),
            _ when this == UnableToValidate => onUnableToValidate(),
            _ => otherwise(Value)
        };

    public void Match(Action onValid, Action onInvalid, Action onUnableToValidate, Action<string> otherwise)
    {
        if (this == Valid) onValid();
        else if (this == Invalid) onInvalid();
        else if (this == UnableToValidate) onUnableToValidate();
        else otherwise(Value);
    }
}
