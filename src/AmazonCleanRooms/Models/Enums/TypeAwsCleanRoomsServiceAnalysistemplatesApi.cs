using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The type of parameter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsCleanRoomsServiceAnalysistemplatesApi>))]
public sealed class TypeAwsCleanRoomsServiceAnalysistemplatesApi : OpenStringEnum<TypeAwsCleanRoomsServiceAnalysistemplatesApi>
{
    private TypeAwsCleanRoomsServiceAnalysistemplatesApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi Smallint = new("SMALLINT");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi Integer = new("INTEGER");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi Bigint = new("BIGINT");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi Decimal = new("DECIMAL");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi Real = new("REAL");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi DoublePrecision = new("DOUBLE_PRECISION");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi Boolean = new("BOOLEAN");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi Char = new("CHAR");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi Varchar = new("VARCHAR");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi Date = new("DATE");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi Timestamp = new("TIMESTAMP");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi Timestamptz = new("TIMESTAMPTZ");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi Time = new("TIME");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi Timetz = new("TIMETZ");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi Varbyte = new("VARBYTE");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi Binary = new("BINARY");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi Byte = new("BYTE");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi Character = new("CHARACTER");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi Double = new("DOUBLE");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi Float = new("FLOAT");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi Int = new("INT");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi Long = new("LONG");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi Numeric = new("NUMERIC");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi Short = new("SHORT");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi String = new("STRING");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi TimestampLtz = new("TIMESTAMP_LTZ");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi TimestampNtz = new("TIMESTAMP_NTZ");

    public static readonly TypeAwsCleanRoomsServiceAnalysistemplatesApi Tinyint = new("TINYINT");

    public TResult Match<TResult>(Func<TResult> onSmallint,
        Func<TResult> onInteger,
        Func<TResult> onBigint,
        Func<TResult> onDecimal,
        Func<TResult> onReal,
        Func<TResult> onDoublePrecision,
        Func<TResult> onBoolean,
        Func<TResult> onChar,
        Func<TResult> onVarchar,
        Func<TResult> onDate,
        Func<TResult> onTimestamp,
        Func<TResult> onTimestamptz,
        Func<TResult> onTime,
        Func<TResult> onTimetz,
        Func<TResult> onVarbyte,
        Func<TResult> onBinary,
        Func<TResult> onByte,
        Func<TResult> onCharacter,
        Func<TResult> onDouble,
        Func<TResult> onFloat,
        Func<TResult> onInt,
        Func<TResult> onLong,
        Func<TResult> onNumeric,
        Func<TResult> onShort,
        Func<TResult> onString,
        Func<TResult> onTimestampLtz,
        Func<TResult> onTimestampNtz,
        Func<TResult> onTinyint,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Smallint => onSmallint(),
            _ when this == Integer => onInteger(),
            _ when this == Bigint => onBigint(),
            _ when this == Decimal => onDecimal(),
            _ when this == Real => onReal(),
            _ when this == DoublePrecision => onDoublePrecision(),
            _ when this == Boolean => onBoolean(),
            _ when this == Char => onChar(),
            _ when this == Varchar => onVarchar(),
            _ when this == Date => onDate(),
            _ when this == Timestamp => onTimestamp(),
            _ when this == Timestamptz => onTimestamptz(),
            _ when this == Time => onTime(),
            _ when this == Timetz => onTimetz(),
            _ when this == Varbyte => onVarbyte(),
            _ when this == Binary => onBinary(),
            _ when this == Byte => onByte(),
            _ when this == Character => onCharacter(),
            _ when this == Double => onDouble(),
            _ when this == Float => onFloat(),
            _ when this == Int => onInt(),
            _ when this == Long => onLong(),
            _ when this == Numeric => onNumeric(),
            _ when this == Short => onShort(),
            _ when this == String => onString(),
            _ when this == TimestampLtz => onTimestampLtz(),
            _ when this == TimestampNtz => onTimestampNtz(),
            _ when this == Tinyint => onTinyint(),
            _ => otherwise(Value)
        };

    public void Match(Action onSmallint,
        Action onInteger,
        Action onBigint,
        Action onDecimal,
        Action onReal,
        Action onDoublePrecision,
        Action onBoolean,
        Action onChar,
        Action onVarchar,
        Action onDate,
        Action onTimestamp,
        Action onTimestamptz,
        Action onTime,
        Action onTimetz,
        Action onVarbyte,
        Action onBinary,
        Action onByte,
        Action onCharacter,
        Action onDouble,
        Action onFloat,
        Action onInt,
        Action onLong,
        Action onNumeric,
        Action onShort,
        Action onString,
        Action onTimestampLtz,
        Action onTimestampNtz,
        Action onTinyint,
        Action<string> otherwise)
    {
        if (this == Smallint) onSmallint();
        else if (this == Integer) onInteger();
        else if (this == Bigint) onBigint();
        else if (this == Decimal) onDecimal();
        else if (this == Real) onReal();
        else if (this == DoublePrecision) onDoublePrecision();
        else if (this == Boolean) onBoolean();
        else if (this == Char) onChar();
        else if (this == Varchar) onVarchar();
        else if (this == Date) onDate();
        else if (this == Timestamp) onTimestamp();
        else if (this == Timestamptz) onTimestamptz();
        else if (this == Time) onTime();
        else if (this == Timetz) onTimetz();
        else if (this == Varbyte) onVarbyte();
        else if (this == Binary) onBinary();
        else if (this == Byte) onByte();
        else if (this == Character) onCharacter();
        else if (this == Double) onDouble();
        else if (this == Float) onFloat();
        else if (this == Int) onInt();
        else if (this == Long) onLong();
        else if (this == Numeric) onNumeric();
        else if (this == Short) onShort();
        else if (this == String) onString();
        else if (this == TimestampLtz) onTimestampLtz();
        else if (this == TimestampNtz) onTimestampNtz();
        else if (this == Tinyint) onTinyint();
        else otherwise(Value);
    }
}
