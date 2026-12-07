using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SelectedAnalysisMethod>))]
public sealed class SelectedAnalysisMethod : OpenStringEnum<SelectedAnalysisMethod>
{
    private SelectedAnalysisMethod(string value) : base(value)
    {
    }

    public static readonly SelectedAnalysisMethod DirectQuery = new("DIRECT_QUERY");

    public static readonly SelectedAnalysisMethod DirectJob = new("DIRECT_JOB");

    public TResult Match<TResult>(Func<TResult> onDirectQuery,
        Func<TResult> onDirectJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectQuery => onDirectQuery(),
            _ when this == DirectJob => onDirectJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectQuery, Action onDirectJob, Action<string> otherwise)
    {
        if (this == DirectQuery) onDirectQuery();
        else if (this == DirectJob) onDirectJob();
        else otherwise(Value);
    }
}
