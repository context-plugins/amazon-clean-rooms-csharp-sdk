using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// Specifies the time period for limiting table usage in queries and jobs. For calendar-based periods, the budget can renew if auto refresh is enabled. For lifetime budgets, the limit applies to the total usage throughout the collaboration. Valid values are: CALENDAR_DAY - Limit table usage per day. CALENDAR_WEEK - Limit table usage per week. CALENDAR_MONTH - Limit table usage per month. LIFETIME - Limit total table usage for the collaboration duration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BudgetType>))]
public sealed class BudgetType : OpenStringEnum<BudgetType>
{
    private BudgetType(string value) : base(value)
    {
    }

    public static readonly BudgetType CalendarDay = new("CALENDAR_DAY");

    public static readonly BudgetType CalendarMonth = new("CALENDAR_MONTH");

    public static readonly BudgetType CalendarWeek = new("CALENDAR_WEEK");

    public static readonly BudgetType Lifetime = new("LIFETIME");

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
