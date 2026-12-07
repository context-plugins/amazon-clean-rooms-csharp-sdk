using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// An indicator as to whether additional analyses (such as Clean Rooms ML) can be applied to the output of the direct query.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AdditionalAnalyses>))]
public sealed class AdditionalAnalyses : OpenStringEnum<AdditionalAnalyses>
{
    private AdditionalAnalyses(string value) : base(value)
    {
    }

    public static readonly AdditionalAnalyses Allowed = new("ALLOWED");

    public static readonly AdditionalAnalyses Required = new("REQUIRED");

    public static readonly AdditionalAnalyses NotAllowed = new("NOT_ALLOWED");

    public TResult Match<TResult>(Func<TResult> onAllowed,
        Func<TResult> onRequired,
        Func<TResult> onNotAllowed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Allowed => onAllowed(),
            _ when this == Required => onRequired(),
            _ when this == NotAllowed => onNotAllowed(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllowed, Action onRequired, Action onNotAllowed, Action<string> otherwise)
    {
        if (this == Allowed) onAllowed();
        else if (this == Required) onRequired();
        else if (this == NotAllowed) onNotAllowed();
        else otherwise(Value);
    }
}
