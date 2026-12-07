using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The status of the analysis log export. Possible values are: IN_PROGRESS – The export is currently running. SUCCESS – The export completed successfully. FAILED – The export failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAnalysisLogExportSummary>))]
public sealed class StatusAnalysisLogExportSummary : OpenStringEnum<StatusAnalysisLogExportSummary>
{
    private StatusAnalysisLogExportSummary(string value) : base(value)
    {
    }

    public static readonly StatusAnalysisLogExportSummary InProgress = new("IN_PROGRESS");

    public static readonly StatusAnalysisLogExportSummary Success = new("SUCCESS");

    public static readonly StatusAnalysisLogExportSummary Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onSuccess,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Success => onSuccess(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onSuccess, Action onFailed, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Success) onSuccess();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
