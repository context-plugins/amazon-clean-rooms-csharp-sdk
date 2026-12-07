using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The worker compute configuration type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsCleanRoomsServiceProtectedjobsApi>))]
public sealed class TypeAwsCleanRoomsServiceProtectedjobsApi : OpenStringEnum<TypeAwsCleanRoomsServiceProtectedjobsApi>
{
    private TypeAwsCleanRoomsServiceProtectedjobsApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsCleanRoomsServiceProtectedjobsApi Cr1X = new("CR.1X");

    public static readonly TypeAwsCleanRoomsServiceProtectedjobsApi Cr4X = new("CR.4X");

    public TResult Match<TResult>(Func<TResult> onCr1X, Func<TResult> onCr4X, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cr1X => onCr1X(),
            _ when this == Cr4X => onCr4X(),
            _ => otherwise(Value)
        };

    public void Match(Action onCr1X, Action onCr4X, Action<string> otherwise)
    {
        if (this == Cr1X) onCr1X();
        else if (this == Cr4X) onCr4X();
        else otherwise(Value);
    }
}
