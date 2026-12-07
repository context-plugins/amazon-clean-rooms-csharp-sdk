using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The analysis method allowed for the configured tables. DIRECT_QUERY allows SQL queries to be run directly on this table. DIRECT_JOB allows PySpark jobs to be run directly on this table. MULTIPLE allows both SQL queries and PySpark jobs to be run directly on this table.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AnalysisMethodConfiguredTablesRequest>))]
public sealed class AnalysisMethodConfiguredTablesRequest : OpenStringEnum<AnalysisMethodConfiguredTablesRequest>
{
    private AnalysisMethodConfiguredTablesRequest(string value) : base(value)
    {
    }

    public static readonly AnalysisMethodConfiguredTablesRequest DirectQuery = new("DIRECT_QUERY");

    public static readonly AnalysisMethodConfiguredTablesRequest DirectJob = new("DIRECT_JOB");

    public static readonly AnalysisMethodConfiguredTablesRequest Multiple = new("MULTIPLE");

    public TResult Match<TResult>(Func<TResult> onDirectQuery,
        Func<TResult> onDirectJob,
        Func<TResult> onMultiple,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectQuery => onDirectQuery(),
            _ when this == DirectJob => onDirectJob(),
            _ when this == Multiple => onMultiple(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectQuery, Action onDirectJob, Action onMultiple, Action<string> otherwise)
    {
        if (this == DirectQuery) onDirectQuery();
        else if (this == DirectJob) onDirectJob();
        else if (this == Multiple) onMultiple();
        else otherwise(Value);
    }
}
