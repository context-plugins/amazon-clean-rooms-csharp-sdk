using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The format of the analysis template in the collaboration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FormatCollaborationAnalysisTemplate>))]
public sealed class FormatCollaborationAnalysisTemplate : OpenStringEnum<FormatCollaborationAnalysisTemplate>
{
    private FormatCollaborationAnalysisTemplate(string value) : base(value)
    {
    }

    public static readonly FormatCollaborationAnalysisTemplate Sql = new("SQL");

    public static readonly FormatCollaborationAnalysisTemplate Pyspark10 = new("PYSPARK_1_0");

    public static readonly FormatCollaborationAnalysisTemplate Pyspark20 = new("PYSPARK_2_0");

    public TResult Match<TResult>(Func<TResult> onSql,
        Func<TResult> onPyspark10,
        Func<TResult> onPyspark20,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sql => onSql(),
            _ when this == Pyspark10 => onPyspark10(),
            _ when this == Pyspark20 => onPyspark20(),
            _ => otherwise(Value)
        };

    public void Match(Action onSql, Action onPyspark10, Action onPyspark20, Action<string> otherwise)
    {
        if (this == Sql) onSql();
        else if (this == Pyspark10) onPyspark10();
        else if (this == Pyspark20) onPyspark20();
        else otherwise(Value);
    }
}
