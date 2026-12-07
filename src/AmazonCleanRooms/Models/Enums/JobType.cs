using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The job type of the rule-based ID mapping job. Valid values include: INCREMENTAL: Processes only new or changed data since the last job run. This is the default job type if the ID mapping workflow was created in Entity Resolution with incrementalRunConfig specified. BATCH: Processes all data from the input source, regardless of previous job runs. This is the default job type if the ID mapping workflow was created in Entity Resolution but incrementalRunConfig wasn't specified. DELETE_ONLY: Processes only deletion requests from BatchDeleteUniqueId, which is set in Entity Resolution. For more inf
/// </summary>
[JsonConverter(typeof(StringEnumConverter<JobType>))]
public sealed class JobType : OpenStringEnum<JobType>
{
    private JobType(string value) : base(value)
    {
    }

    public static readonly JobType Batch = new("BATCH");

    public static readonly JobType Incremental = new("INCREMENTAL");

    public static readonly JobType DeleteOnly = new("DELETE_ONLY");

    public TResult Match<TResult>(Func<TResult> onBatch,
        Func<TResult> onIncremental,
        Func<TResult> onDeleteOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Batch => onBatch(),
            _ when this == Incremental => onIncremental(),
            _ when this == DeleteOnly => onDeleteOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onBatch, Action onIncremental, Action onDeleteOnly, Action<string> otherwise)
    {
        if (this == Batch) onBatch();
        else if (this == Incremental) onIncremental();
        else if (this == DeleteOnly) onDeleteOnly();
        else otherwise(Value);
    }
}
