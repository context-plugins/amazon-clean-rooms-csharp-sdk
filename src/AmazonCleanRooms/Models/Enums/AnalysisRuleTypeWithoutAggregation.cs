using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AnalysisRuleTypeWithoutAggregation>))]
public sealed class AnalysisRuleTypeWithoutAggregation : OpenStringEnum<AnalysisRuleTypeWithoutAggregation>
{
    private AnalysisRuleTypeWithoutAggregation(string value) : base(value)
    {
    }

    public static readonly AnalysisRuleTypeWithoutAggregation Custom = new("CUSTOM");

    public TResult Match<TResult>(Func<TResult> onCustom, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Custom => onCustom(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustom, Action<string> otherwise)
    {
        if (this == Custom) onCustom();
        else otherwise(Value);
    }
}
