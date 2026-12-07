using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The data type of the column, which determines how the synthetic data generation algorithm processes and synthesizes values for this column.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ColumnType>))]
public sealed class ColumnType : OpenStringEnum<ColumnType>
{
    private ColumnType(string value) : base(value)
    {
    }

    public static readonly ColumnType Categorical = new("CATEGORICAL");

    public static readonly ColumnType Numerical = new("NUMERICAL");

    public TResult Match<TResult>(Func<TResult> onCategorical,
        Func<TResult> onNumerical,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Categorical => onCategorical(),
            _ when this == Numerical => onNumerical(),
            _ => otherwise(Value)
        };

    public void Match(Action onCategorical, Action onNumerical, Action<string> otherwise)
    {
        if (this == Categorical) onCategorical();
        else if (this == Numerical) onNumerical();
        else otherwise(Value);
    }
}
