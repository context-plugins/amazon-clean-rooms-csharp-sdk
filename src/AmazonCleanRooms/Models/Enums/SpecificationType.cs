using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The type of specification for this change.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SpecificationType>))]
public sealed class SpecificationType : OpenStringEnum<SpecificationType>
{
    private SpecificationType(string value) : base(value)
    {
    }

    public static readonly SpecificationType Member = new("MEMBER");

    public static readonly SpecificationType Collaboration = new("COLLABORATION");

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
