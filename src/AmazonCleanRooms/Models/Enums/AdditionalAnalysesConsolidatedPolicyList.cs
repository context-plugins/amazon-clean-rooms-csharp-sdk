using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// Additional analyses for the consolidated policy list.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AdditionalAnalysesConsolidatedPolicyList>))]
public sealed class AdditionalAnalysesConsolidatedPolicyList : OpenStringEnum<AdditionalAnalysesConsolidatedPolicyList>
{
    private AdditionalAnalysesConsolidatedPolicyList(string value) : base(value)
    {
    }

    public static readonly AdditionalAnalysesConsolidatedPolicyList Allowed = new("ALLOWED");

    public static readonly AdditionalAnalysesConsolidatedPolicyList Required = new("REQUIRED");

    public static readonly AdditionalAnalysesConsolidatedPolicyList NotAllowed = new("NOT_ALLOWED");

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
