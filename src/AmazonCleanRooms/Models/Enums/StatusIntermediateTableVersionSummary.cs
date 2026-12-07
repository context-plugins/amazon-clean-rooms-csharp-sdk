using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The status of the version.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusIntermediateTableVersionSummary>))]
public sealed class StatusIntermediateTableVersionSummary : OpenStringEnum<StatusIntermediateTableVersionSummary>
{
    private StatusIntermediateTableVersionSummary(string value) : base(value)
    {
    }

    public static readonly StatusIntermediateTableVersionSummary PopulateStarted = new("POPULATE_STARTED");

    public static readonly StatusIntermediateTableVersionSummary PopulateSuccess = new("POPULATE_SUCCESS");

    public static readonly StatusIntermediateTableVersionSummary PopulateFailed = new("POPULATE_FAILED");

    public static readonly StatusIntermediateTableVersionSummary RetentionPeriodExpired = new(
        "RETENTION_PERIOD_EXPIRED");

    public TResult Match<TResult>(Func<TResult> onPopulateStarted,
        Func<TResult> onPopulateSuccess,
        Func<TResult> onPopulateFailed,
        Func<TResult> onRetentionPeriodExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PopulateStarted => onPopulateStarted(),
            _ when this == PopulateSuccess => onPopulateSuccess(),
            _ when this == PopulateFailed => onPopulateFailed(),
            _ when this == RetentionPeriodExpired => onRetentionPeriodExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onPopulateStarted,
        Action onPopulateSuccess,
        Action onPopulateFailed,
        Action onRetentionPeriodExpired,
        Action<string> otherwise)
    {
        if (this == PopulateStarted) onPopulateStarted();
        else if (this == PopulateSuccess) onPopulateSuccess();
        else if (this == PopulateFailed) onPopulateFailed();
        else if (this == RetentionPeriodExpired) onRetentionPeriodExpired();
        else otherwise(Value);
    }
}
