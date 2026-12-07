using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The type of budget parameter being configured.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsCleanRoomsServicePrivacybudgettemplatesApi>))]
public sealed class TypeAwsCleanRoomsServicePrivacybudgettemplatesApi : OpenStringEnum<TypeAwsCleanRoomsServicePrivacybudgettemplatesApi>
{
    private TypeAwsCleanRoomsServicePrivacybudgettemplatesApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsCleanRoomsServicePrivacybudgettemplatesApi CalendarDay = new("CALENDAR_DAY");

    public static readonly TypeAwsCleanRoomsServicePrivacybudgettemplatesApi CalendarMonth = new("CALENDAR_MONTH");

    public static readonly TypeAwsCleanRoomsServicePrivacybudgettemplatesApi CalendarWeek = new("CALENDAR_WEEK");

    public static readonly TypeAwsCleanRoomsServicePrivacybudgettemplatesApi Lifetime = new("LIFETIME");

    public TResult Match<TResult>(Func<TResult> onCalendarDay,
        Func<TResult> onCalendarMonth,
        Func<TResult> onCalendarWeek,
        Func<TResult> onLifetime,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CalendarDay => onCalendarDay(),
            _ when this == CalendarMonth => onCalendarMonth(),
            _ when this == CalendarWeek => onCalendarWeek(),
            _ when this == Lifetime => onLifetime(),
            _ => otherwise(Value)
        };

    public void Match(Action onCalendarDay,
        Action onCalendarMonth,
        Action onCalendarWeek,
        Action onLifetime,
        Action<string> otherwise)
    {
        if (this == CalendarDay) onCalendarDay();
        else if (this == CalendarMonth) onCalendarMonth();
        else if (this == CalendarWeek) onCalendarWeek();
        else if (this == Lifetime) onLifetime();
        else otherwise(Value);
    }
}
