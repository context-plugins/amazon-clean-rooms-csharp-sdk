using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeGetSchemaAnalysisRule>))]
public sealed class TypeGetSchemaAnalysisRule : OpenStringEnum<TypeGetSchemaAnalysisRule>
{
    private TypeGetSchemaAnalysisRule(string value) : base(value)
    {
    }

    public static readonly TypeGetSchemaAnalysisRule Aggregation = new("AGGREGATION");

    public static readonly TypeGetSchemaAnalysisRule List = new("LIST");

    public static readonly TypeGetSchemaAnalysisRule Custom = new("CUSTOM");

    public static readonly TypeGetSchemaAnalysisRule IdMappingTable = new("ID_MAPPING_TABLE");

    public TResult Match<TResult>(Func<TResult> onAggregation,
        Func<TResult> onList,
        Func<TResult> onCustom,
        Func<TResult> onIdMappingTable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Aggregation => onAggregation(),
            _ when this == List => onList(),
            _ when this == Custom => onCustom(),
            _ when this == IdMappingTable => onIdMappingTable(),
            _ => otherwise(Value)
        };

    public void Match(Action onAggregation,
        Action onList,
        Action onCustom,
        Action onIdMappingTable,
        Action<string> otherwise)
    {
        if (this == Aggregation) onAggregation();
        else if (this == List) onList();
        else if (this == Custom) onCustom();
        else if (this == IdMappingTable) onIdMappingTable();
        else otherwise(Value);
    }
}
