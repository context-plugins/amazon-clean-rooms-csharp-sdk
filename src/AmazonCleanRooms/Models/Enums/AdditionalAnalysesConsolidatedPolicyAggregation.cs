using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// Additional analyses for the consolidated policy aggregation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AdditionalAnalysesConsolidatedPolicyAggregation>))]
public sealed class AdditionalAnalysesConsolidatedPolicyAggregation : OpenStringEnum<AdditionalAnalysesConsolidatedPolicyAggregation>
{
    private AdditionalAnalysesConsolidatedPolicyAggregation(string value) : base(value)
    {
    }

    public static readonly AdditionalAnalysesConsolidatedPolicyAggregation Allowed = new("ALLOWED");

    public static readonly AdditionalAnalysesConsolidatedPolicyAggregation Required = new("REQUIRED");

    public static readonly AdditionalAnalysesConsolidatedPolicyAggregation NotAllowed = new("NOT_ALLOWED");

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
