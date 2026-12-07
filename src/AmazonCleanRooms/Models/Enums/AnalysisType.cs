using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The type of analysis that can be performed on the schema. A schema can have an analysisType of DIRECT_ANALYSIS, ADDITIONAL_ANALYSIS_FOR_AUDIENCE_GENERATION, or both.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AnalysisType>))]
public sealed class AnalysisType : OpenStringEnum<AnalysisType>
{
    private AnalysisType(string value) : base(value)
    {
    }

    public static readonly AnalysisType DirectAnalysis = new("DIRECT_ANALYSIS");

    public static readonly AnalysisType AdditionalAnalysis = new("ADDITIONAL_ANALYSIS");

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
