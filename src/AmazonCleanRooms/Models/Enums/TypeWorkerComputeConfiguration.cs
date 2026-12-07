using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The worker compute configuration type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeWorkerComputeConfiguration>))]
public sealed class TypeWorkerComputeConfiguration : OpenStringEnum<TypeWorkerComputeConfiguration>
{
    private TypeWorkerComputeConfiguration(string value) : base(value)
    {
    }

    public static readonly TypeWorkerComputeConfiguration Cr1X = new("CR.1X");

    public static readonly TypeWorkerComputeConfiguration Cr4X = new("CR.4X");

    public static readonly TypeWorkerComputeConfiguration Cr8X = new("CR.8X");

    public TResult Match<TResult>(Func<TResult> onCr1X,
        Func<TResult> onCr4X,
        Func<TResult> onCr8X,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cr1X => onCr1X(),
            _ when this == Cr4X => onCr4X(),
            _ when this == Cr8X => onCr8X(),
            _ => otherwise(Value)
        };

    public void Match(Action onCr1X, Action onCr4X, Action onCr8X, Action<string> otherwise)
    {
        if (this == Cr1X) onCr1X();
        else if (this == Cr4X) onCr4X();
        else if (this == Cr8X) onCr8X();
        else otherwise(Value);
    }
}
