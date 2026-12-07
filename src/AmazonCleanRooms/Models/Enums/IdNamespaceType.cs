using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The ID namespace type for this ID namespace association.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IdNamespaceType>))]
public sealed class IdNamespaceType : OpenStringEnum<IdNamespaceType>
{
    private IdNamespaceType(string value) : base(value)
    {
    }

    public static readonly IdNamespaceType Source = new("SOURCE");

    public static readonly IdNamespaceType Target = new("TARGET");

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
