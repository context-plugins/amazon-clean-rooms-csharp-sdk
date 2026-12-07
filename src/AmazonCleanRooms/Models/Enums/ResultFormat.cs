using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// Intended file format of the result.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResultFormat>))]
public sealed class ResultFormat : OpenStringEnum<ResultFormat>
{
    private ResultFormat(string value) : base(value)
    {
    }

    public static readonly ResultFormat Csv = new("CSV");

    public static readonly ResultFormat Parquet = new("PARQUET");

    public TResult Match<TResult>(Func<TResult> onCsv, Func<TResult> onParquet, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Csv => onCsv(),
            _ when this == Parquet => onParquet(),
            _ => otherwise(Value)
        };

    public void Match(Action onCsv, Action onParquet, Action<string> otherwise)
    {
        if (this == Csv) onCsv();
        else if (this == Parquet) onParquet();
        else otherwise(Value);
    }
}
