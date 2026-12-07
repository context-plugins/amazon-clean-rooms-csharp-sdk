using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// An indicator as to whether additional analyses (such as Clean Rooms ML) can be applied to the output of the direct query. The additionalAnalyses parameter is currently supported for the list analysis rule (AnalysisRuleList) and the custom analysis rule (AnalysisRuleCustom).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AdditionalAnalysesAnalysisRuleAggregation>))]
public sealed class AdditionalAnalysesAnalysisRuleAggregation : OpenStringEnum<AdditionalAnalysesAnalysisRuleAggregation>
{
    private AdditionalAnalysesAnalysisRuleAggregation(string value) : base(value)
    {
    }

    public static readonly AdditionalAnalysesAnalysisRuleAggregation Allowed = new("ALLOWED");

    public static readonly AdditionalAnalysesAnalysisRuleAggregation Required = new("REQUIRED");

    public static readonly AdditionalAnalysesAnalysisRuleAggregation NotAllowed = new("NOT_ALLOWED");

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
