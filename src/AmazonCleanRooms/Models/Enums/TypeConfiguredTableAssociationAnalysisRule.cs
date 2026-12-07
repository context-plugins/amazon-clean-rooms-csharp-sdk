using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The type of the configured table association analysis rule.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeConfiguredTableAssociationAnalysisRule>))]
public sealed class TypeConfiguredTableAssociationAnalysisRule : OpenStringEnum<TypeConfiguredTableAssociationAnalysisRule>
{
    private TypeConfiguredTableAssociationAnalysisRule(string value) : base(value)
    {
    }

    public static readonly TypeConfiguredTableAssociationAnalysisRule Aggregation = new("AGGREGATION");

    public static readonly TypeConfiguredTableAssociationAnalysisRule List = new("LIST");

    public static readonly TypeConfiguredTableAssociationAnalysisRule Custom = new("CUSTOM");

    public TResult Match<TResult>(Func<TResult> onAggregation,
        Func<TResult> onList,
        Func<TResult> onCustom,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Aggregation => onAggregation(),
            _ when this == List => onList(),
            _ when this == Custom => onCustom(),
            _ => otherwise(Value)
        };

    public void Match(Action onAggregation, Action onList, Action onCustom, Action<string> otherwise)
    {
        if (this == Aggregation) onAggregation();
        else if (this == List) onList();
        else if (this == Custom) onCustom();
        else otherwise(Value);
    }
}
