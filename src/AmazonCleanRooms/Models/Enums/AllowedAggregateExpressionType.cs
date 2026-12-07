using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// Specifies whether a query can aggregate a transformed column. This applies to the arguments of both aggregate and window functions. Valid values are: COLUMNS_ONLY – A query can aggregate only a direct column reference, such as SUM(amount), or a constant. Clean Rooms rejects a query that transforms a column and then aggregates it, such as SUM(amount * 2) or SUM(ROUND(amount)). ANY_EXPRESSION – A query can aggregate any expression. This includes arithmetic, such as SUM(price * quantity); a cast, such as SUM(CAST(amount AS DECIMAL)); a nested function call, such as SUM(COALESCE(amount, 0)); and a
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AllowedAggregateExpressionType>))]
public sealed class AllowedAggregateExpressionType : OpenStringEnum<AllowedAggregateExpressionType>
{
    private AllowedAggregateExpressionType(string value) : base(value)
    {
    }

    public static readonly AllowedAggregateExpressionType ColumnsOnly = new("COLUMNS_ONLY");

    public static readonly AllowedAggregateExpressionType AnyExpression = new("ANY_EXPRESSION");

    public TResult Match<TResult>(Func<TResult> onColumnsOnly,
        Func<TResult> onAnyExpression,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ColumnsOnly => onColumnsOnly(),
            _ when this == AnyExpression => onAnyExpression(),
            _ => otherwise(Value)
        };

    public void Match(Action onColumnsOnly, Action onAnyExpression, Action<string> otherwise)
    {
        if (this == ColumnsOnly) onColumnsOnly();
        else if (this == AnyExpression) onAnyExpression();
        else otherwise(Value);
    }
}
