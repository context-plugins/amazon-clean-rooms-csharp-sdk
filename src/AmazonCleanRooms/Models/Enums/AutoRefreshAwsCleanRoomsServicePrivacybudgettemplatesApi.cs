using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// Whether this individual budget parameter automatically refreshes when the budget period resets.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutoRefreshAwsCleanRoomsServicePrivacybudgettemplatesApi>))]
public sealed class AutoRefreshAwsCleanRoomsServicePrivacybudgettemplatesApi : OpenStringEnum<AutoRefreshAwsCleanRoomsServicePrivacybudgettemplatesApi>
{
    private AutoRefreshAwsCleanRoomsServicePrivacybudgettemplatesApi(string value) : base(value)
    {
    }

    public static readonly AutoRefreshAwsCleanRoomsServicePrivacybudgettemplatesApi Enabled = new("ENABLED");

    public static readonly AutoRefreshAwsCleanRoomsServicePrivacybudgettemplatesApi Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
