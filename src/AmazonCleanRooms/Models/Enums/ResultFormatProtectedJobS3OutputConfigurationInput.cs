using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The file format of the protected job results. If you don't specify a format, results are written as CSV.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResultFormatProtectedJobS3OutputConfigurationInput>))]
public sealed class ResultFormatProtectedJobS3OutputConfigurationInput : OpenStringEnum<ResultFormatProtectedJobS3OutputConfigurationInput>
{
    private ResultFormatProtectedJobS3OutputConfigurationInput(string value) : base(value)
    {
    }

    public static readonly ResultFormatProtectedJobS3OutputConfigurationInput Csv = new("CSV");

    public static readonly ResultFormatProtectedJobS3OutputConfigurationInput Parquet = new("PARQUET");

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
