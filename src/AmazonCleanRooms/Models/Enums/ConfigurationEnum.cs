using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ConfigurationEnum>))]
public sealed class ConfigurationEnum : OpenStringEnum<ConfigurationEnum>
{
    private ConfigurationEnum(string value) : base(value)
    {
    }

    public static readonly ConfigurationEnum DifferentialPrivacy = new("DIFFERENTIAL_PRIVACY");

    public TResult Match<TResult>(Func<TResult> onDifferentialPrivacy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DifferentialPrivacy => onDifferentialPrivacy(),
            _ => otherwise(Value)
        };

    public void Match(Action onDifferentialPrivacy, Action<string> otherwise)
    {
        if (this == DifferentialPrivacy) onDifferentialPrivacy();
        else otherwise(Value);
    }
}
