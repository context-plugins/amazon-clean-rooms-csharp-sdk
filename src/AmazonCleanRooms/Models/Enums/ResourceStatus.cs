using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The current status of the child resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceStatus>))]
public sealed class ResourceStatus : OpenStringEnum<ResourceStatus>
{
    private ResourceStatus(string value) : base(value)
    {
    }

    public static readonly ResourceStatus Created = new("CREATED");

    public static readonly ResourceStatus PopulateStarted = new("POPULATE_STARTED");

    public static readonly ResourceStatus PopulateSuccess = new("POPULATE_SUCCESS");

    public static readonly ResourceStatus PopulateFailed = new("POPULATE_FAILED");

    public static readonly ResourceStatus DisallowedByDataProvider = new("DISALLOWED_BY_DATA_PROVIDER");

    public static readonly ResourceStatus BaseTableRemoved = new("BASE_TABLE_REMOVED");

    public static readonly ResourceStatus RetentionPeriodExpired = new("RETENTION_PERIOD_EXPIRED");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onPopulateStarted,
        Func<TResult> onPopulateSuccess,
        Func<TResult> onPopulateFailed,
        Func<TResult> onDisallowedByDataProvider,
        Func<TResult> onBaseTableRemoved,
        Func<TResult> onRetentionPeriodExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == PopulateStarted => onPopulateStarted(),
            _ when this == PopulateSuccess => onPopulateSuccess(),
            _ when this == PopulateFailed => onPopulateFailed(),
            _ when this == DisallowedByDataProvider => onDisallowedByDataProvider(),
            _ when this == BaseTableRemoved => onBaseTableRemoved(),
            _ when this == RetentionPeriodExpired => onRetentionPeriodExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated,
        Action onPopulateStarted,
        Action onPopulateSuccess,
        Action onPopulateFailed,
        Action onDisallowedByDataProvider,
        Action onBaseTableRemoved,
        Action onRetentionPeriodExpired,
        Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == PopulateStarted) onPopulateStarted();
        else if (this == PopulateSuccess) onPopulateSuccess();
        else if (this == PopulateFailed) onPopulateFailed();
        else if (this == DisallowedByDataProvider) onDisallowedByDataProvider();
        else if (this == BaseTableRemoved) onBaseTableRemoved();
        else if (this == RetentionPeriodExpired) onRetentionPeriodExpired();
        else otherwise(Value);
    }
}
