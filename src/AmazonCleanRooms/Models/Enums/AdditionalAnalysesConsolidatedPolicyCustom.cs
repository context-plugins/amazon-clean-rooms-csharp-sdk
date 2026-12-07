using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// Additional analyses for the consolidated policy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AdditionalAnalysesConsolidatedPolicyCustom>))]
public sealed class AdditionalAnalysesConsolidatedPolicyCustom : OpenStringEnum<AdditionalAnalysesConsolidatedPolicyCustom>
{
    private AdditionalAnalysesConsolidatedPolicyCustom(string value) : base(value)
    {
    }

    public static readonly AdditionalAnalysesConsolidatedPolicyCustom Allowed = new("ALLOWED");

    public static readonly AdditionalAnalysesConsolidatedPolicyCustom Required = new("REQUIRED");

    public static readonly AdditionalAnalysesConsolidatedPolicyCustom NotAllowed = new("NOT_ALLOWED");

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
