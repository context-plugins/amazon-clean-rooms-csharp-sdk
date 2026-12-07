using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The type of analysis for the protected query. The results of the query can be analyzed directly (DIRECT_ANALYSIS) or used as input into additional analyses (ADDITIONAL_ANALYSIS), such as a query that is a seed for a lookalike ML model.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AnalysisTypeAwsCleanRoomsServiceProtectedQueriesApi>))]
public sealed class AnalysisTypeAwsCleanRoomsServiceProtectedQueriesApi : OpenStringEnum<AnalysisTypeAwsCleanRoomsServiceProtectedQueriesApi>
{
    private AnalysisTypeAwsCleanRoomsServiceProtectedQueriesApi(string value) : base(value)
    {
    }

    public static readonly AnalysisTypeAwsCleanRoomsServiceProtectedQueriesApi DirectAnalysis = new("DIRECT_ANALYSIS");

    public static readonly AnalysisTypeAwsCleanRoomsServiceProtectedQueriesApi AdditionalAnalysis = new(
        "ADDITIONAL_ANALYSIS");

    public TResult Match<TResult>(Func<TResult> onDirectAnalysis,
        Func<TResult> onAdditionalAnalysis,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectAnalysis => onDirectAnalysis(),
            _ when this == AdditionalAnalysis => onAdditionalAnalysis(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectAnalysis, Action onAdditionalAnalysis, Action<string> otherwise)
    {
        if (this == DirectAnalysis) onDirectAnalysis();
        else if (this == AdditionalAnalysis) onAdditionalAnalysis();
        else otherwise(Value);
    }
}
