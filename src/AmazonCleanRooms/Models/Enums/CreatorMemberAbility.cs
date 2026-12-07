using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CreatorMemberAbility>))]
public sealed class CreatorMemberAbility : OpenStringEnum<CreatorMemberAbility>
{
    private CreatorMemberAbility(string value) : base(value)
    {
    }

    public static readonly CreatorMemberAbility CanQuery = new("CAN_QUERY");

    public static readonly CreatorMemberAbility CanReceiveResults = new("CAN_RECEIVE_RESULTS");

    public static readonly CreatorMemberAbility CanRunJob = new("CAN_RUN_JOB");

    public static readonly CreatorMemberAbility CanExportQueryAnalysisLog = new("CAN_EXPORT_QUERY_ANALYSIS_LOG");

    public TResult Match<TResult>(Func<TResult> onCanQuery,
        Func<TResult> onCanReceiveResults,
        Func<TResult> onCanRunJob,
        Func<TResult> onCanExportQueryAnalysisLog,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CanQuery => onCanQuery(),
            _ when this == CanReceiveResults => onCanReceiveResults(),
            _ when this == CanRunJob => onCanRunJob(),
            _ when this == CanExportQueryAnalysisLog => onCanExportQueryAnalysisLog(),
            _ => otherwise(Value)
        };

    public void Match(Action onCanQuery,
        Action onCanReceiveResults,
        Action onCanRunJob,
        Action onCanExportQueryAnalysisLog,
        Action<string> otherwise)
    {
        if (this == CanQuery) onCanQuery();
        else if (this == CanReceiveResults) onCanReceiveResults();
        else if (this == CanRunJob) onCanRunJob();
        else if (this == CanExportQueryAnalysisLog) onCanExportQueryAnalysisLog();
        else otherwise(Value);
    }
}
