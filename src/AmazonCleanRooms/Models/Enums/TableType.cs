using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// Type of the Configured Table DataSource, example: Glue, Snowflake, Athena, Databricks
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TableType>))]
public sealed class TableType : OpenStringEnum<TableType>
{
    private TableType(string value) : base(value)
    {
    }

    public static readonly TableType Glue = new("GLUE");

    public static readonly TableType Snowflake = new("SNOWFLAKE");

    public static readonly TableType Athena = new("ATHENA");

    public static readonly TableType Databricks = new("DATABRICKS");

    public TResult Match<TResult>(Func<TResult> onGlue,
        Func<TResult> onSnowflake,
        Func<TResult> onAthena,
        Func<TResult> onDatabricks,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Glue => onGlue(),
            _ when this == Snowflake => onSnowflake(),
            _ when this == Athena => onAthena(),
            _ when this == Databricks => onDatabricks(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlue, Action onSnowflake, Action onAthena, Action onDatabricks, Action<string> otherwise)
    {
        if (this == Glue) onGlue();
        else if (this == Snowflake) onSnowflake();
        else if (this == Athena) onAthena();
        else if (this == Databricks) onDatabricks();
        else otherwise(Value);
    }
}
