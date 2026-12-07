using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The status of the schema, indicating if it is ready to query.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusSchemaStatusDetail>))]
public sealed class StatusSchemaStatusDetail : OpenStringEnum<StatusSchemaStatusDetail>
{
    private StatusSchemaStatusDetail(string value) : base(value)
    {
    }

    public static readonly StatusSchemaStatusDetail Ready = new("READY");

    public static readonly StatusSchemaStatusDetail NotReady = new("NOT_READY");

    public TResult Match<TResult>(Func<TResult> onReady, Func<TResult> onNotReady, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ready => onReady(),
            _ when this == NotReady => onNotReady(),
            _ => otherwise(Value)
        };

    public void Match(Action onReady, Action onNotReady, Action<string> otherwise)
    {
        if (this == Ready) onReady();
        else if (this == NotReady) onNotReady();
        else otherwise(Value);
    }
}
