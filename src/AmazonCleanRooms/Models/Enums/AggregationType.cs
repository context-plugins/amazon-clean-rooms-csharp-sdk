using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The type of aggregation function that was run.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AggregationType>))]
public sealed class AggregationType : OpenStringEnum<AggregationType>
{
    private AggregationType(string value) : base(value)
    {
    }

    public static readonly AggregationType Avg = new("AVG");

    public static readonly AggregationType Count = new("COUNT");

    public static readonly AggregationType CountDistinct = new("COUNT_DISTINCT");

    public static readonly AggregationType Sum = new("SUM");

    public static readonly AggregationType Stddev = new("STDDEV");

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
