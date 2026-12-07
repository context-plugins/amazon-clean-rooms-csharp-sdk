using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The type of the input source of the ID mapping table.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsCleanRoomsServiceIdmappingtablesApi>))]
public sealed class TypeAwsCleanRoomsServiceIdmappingtablesApi : OpenStringEnum<TypeAwsCleanRoomsServiceIdmappingtablesApi>
{
    private TypeAwsCleanRoomsServiceIdmappingtablesApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsCleanRoomsServiceIdmappingtablesApi Source = new("SOURCE");

    public static readonly TypeAwsCleanRoomsServiceIdmappingtablesApi Target = new("TARGET");

    public TResult Match<TResult>(Func<TResult> onSource, Func<TResult> onTarget, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Source => onSource(),
            _ when this == Target => onTarget(),
            _ => otherwise(Value)
        };

    public void Match(Action onSource, Action onTarget, Action<string> otherwise)
    {
        if (this == Source) onSource();
        else if (this == Target) onTarget();
        else otherwise(Value);
    }
}
