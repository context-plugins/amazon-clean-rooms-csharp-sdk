using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The analytics engine for the collaboration. After July 16, 2025, the CLEAN_ROOMS_SQL parameter will no longer be available.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AnalyticsEngine>))]
public sealed class AnalyticsEngine : OpenStringEnum<AnalyticsEngine>
{
    private AnalyticsEngine(string value) : base(value)
    {
    }

    public static readonly AnalyticsEngine Spark = new("SPARK");

    public static readonly AnalyticsEngine CleanRoomsSql = new("CLEAN_ROOMS_SQL");

    public TResult Match<TResult>(Func<TResult> onSpark,
        Func<TResult> onCleanRoomsSql,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Spark => onSpark(),
            _ when this == CleanRoomsSql => onCleanRoomsSql(),
            _ => otherwise(Value)
        };

    public void Match(Action onSpark, Action onCleanRoomsSql, Action<string> otherwise)
    {
        if (this == Spark) onSpark();
        else if (this == CleanRoomsSql) onCleanRoomsSql();
        else otherwise(Value);
    }
}
