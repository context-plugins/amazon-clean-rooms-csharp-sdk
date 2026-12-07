using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The type of schema object.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeSchemaSummary>))]
public sealed class TypeSchemaSummary : OpenStringEnum<TypeSchemaSummary>
{
    private TypeSchemaSummary(string value) : base(value)
    {
    }

    public static readonly TypeSchemaSummary Table = new("TABLE");

    public static readonly TypeSchemaSummary IdMappingTable = new("ID_MAPPING_TABLE");

    public static readonly TypeSchemaSummary IntermediateTable = new("INTERMEDIATE_TABLE");

    public TResult Match<TResult>(Func<TResult> onTable,
        Func<TResult> onIdMappingTable,
        Func<TResult> onIntermediateTable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Table => onTable(),
            _ when this == IdMappingTable => onIdMappingTable(),
            _ when this == IntermediateTable => onIntermediateTable(),
            _ => otherwise(Value)
        };

    public void Match(Action onTable, Action onIdMappingTable, Action onIntermediateTable, Action<string> otherwise)
    {
        if (this == Table) onTable();
        else if (this == IdMappingTable) onIdMappingTable();
        else if (this == IntermediateTable) onIntermediateTable();
        else otherwise(Value);
    }
}
