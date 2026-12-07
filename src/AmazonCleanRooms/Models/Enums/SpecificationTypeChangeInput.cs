using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The type of specification for the change. Currently supports MEMBER for member-related changes.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SpecificationTypeChangeInput>))]
public sealed class SpecificationTypeChangeInput : OpenStringEnum<SpecificationTypeChangeInput>
{
    private SpecificationTypeChangeInput(string value) : base(value)
    {
    }

    public static readonly SpecificationTypeChangeInput Member = new("MEMBER");

    public static readonly SpecificationTypeChangeInput Collaboration = new("COLLABORATION");

    public TResult Match<TResult>(Func<TResult> onMember,
        Func<TResult> onCollaboration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Member => onMember(),
            _ when this == Collaboration => onCollaboration(),
            _ => otherwise(Value)
        };

    public void Match(Action onMember, Action onCollaboration, Action<string> otherwise)
    {
        if (this == Member) onMember();
        else if (this == Collaboration) onCollaboration();
        else otherwise(Value);
    }
}
