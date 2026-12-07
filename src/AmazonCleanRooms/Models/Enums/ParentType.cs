using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The type of dependency, either direct or indirect. A direct dependency is a table explicitly referenced in the stored query. An indirect dependency is a table referenced through another intermediate table.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ParentType>))]
public sealed class ParentType : OpenStringEnum<ParentType>
{
    private ParentType(string value) : base(value)
    {
    }

    public static readonly ParentType Direct = new("DIRECT");

    public static readonly ParentType Indirect = new("INDIRECT");

    public TResult Match<TResult>(Func<TResult> onDirect, Func<TResult> onIndirect, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Direct => onDirect(),
            _ when this == Indirect => onIndirect(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirect, Action onIndirect, Action<string> otherwise)
    {
        if (this == Direct) onDirect();
        else if (this == Indirect) onIndirect();
        else otherwise(Value);
    }
}
