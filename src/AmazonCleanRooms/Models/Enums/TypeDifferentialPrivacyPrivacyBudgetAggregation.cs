using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The different types of aggregation functions that you can perform.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeDifferentialPrivacyPrivacyBudgetAggregation>))]
public sealed class TypeDifferentialPrivacyPrivacyBudgetAggregation : OpenStringEnum<TypeDifferentialPrivacyPrivacyBudgetAggregation>
{
    private TypeDifferentialPrivacyPrivacyBudgetAggregation(string value) : base(value)
    {
    }

    public static readonly TypeDifferentialPrivacyPrivacyBudgetAggregation Avg = new("AVG");

    public static readonly TypeDifferentialPrivacyPrivacyBudgetAggregation Count = new("COUNT");

    public static readonly TypeDifferentialPrivacyPrivacyBudgetAggregation CountDistinct = new("COUNT_DISTINCT");

    public static readonly TypeDifferentialPrivacyPrivacyBudgetAggregation Sum = new("SUM");

    public static readonly TypeDifferentialPrivacyPrivacyBudgetAggregation Stddev = new("STDDEV");

    public TResult Match<TResult>(Func<TResult> onAvg,
        Func<TResult> onCount,
        Func<TResult> onCountDistinct,
        Func<TResult> onSum,
        Func<TResult> onStddev,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Avg => onAvg(),
            _ when this == Count => onCount(),
            _ when this == CountDistinct => onCountDistinct(),
            _ when this == Sum => onSum(),
            _ when this == Stddev => onStddev(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvg,
        Action onCount,
        Action onCountDistinct,
        Action onSum,
        Action onStddev,
        Action<string> otherwise)
    {
        if (this == Avg) onAvg();
        else if (this == Count) onCount();
        else if (this == CountDistinct) onCountDistinct();
        else if (this == Sum) onSum();
        else if (this == Stddev) onStddev();
        else otherwise(Value);
    }
}
