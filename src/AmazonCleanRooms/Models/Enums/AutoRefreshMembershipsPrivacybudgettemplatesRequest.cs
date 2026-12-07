using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// How often the privacy budget refreshes. If you plan to regularly bring new data into the collaboration, you can use CALENDAR_MONTH to automatically get a new privacy budget for the collaboration every calendar month. Choosing this option allows arbitrary amounts of information to be revealed about rows of the data when repeatedly queries across refreshes. Avoid choosing this if the same rows will be repeatedly queried between privacy budget refreshes.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutoRefreshMembershipsPrivacybudgettemplatesRequest>))]
public sealed class AutoRefreshMembershipsPrivacybudgettemplatesRequest : OpenStringEnum<AutoRefreshMembershipsPrivacybudgettemplatesRequest>
{
    private AutoRefreshMembershipsPrivacybudgettemplatesRequest(string value) : base(value)
    {
    }

    public static readonly AutoRefreshMembershipsPrivacybudgettemplatesRequest CalendarMonth = new("CALENDAR_MONTH");

    public static readonly AutoRefreshMembershipsPrivacybudgettemplatesRequest None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onCalendarMonth,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CalendarMonth => onCalendarMonth(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onCalendarMonth, Action onNone, Action<string> otherwise)
    {
        if (this == CalendarMonth) onCalendarMonth();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
