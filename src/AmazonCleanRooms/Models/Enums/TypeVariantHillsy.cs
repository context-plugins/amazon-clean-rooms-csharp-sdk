using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The type of the parent table.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeVariantHillsy>))]
public sealed class TypeVariantHillsy : OpenStringEnum<TypeVariantHillsy>
{
    private TypeVariantHillsy(string value) : base(value)
    {
    }

    public static readonly TypeVariantHillsy Table = new("TABLE");

    public static readonly TypeVariantHillsy IntermediateTable = new("INTERMEDIATE_TABLE");

    public static readonly TypeVariantHillsy IdMappingTable = new("ID_MAPPING_TABLE");

    public TResult Match<TResult>(Func<TResult> onTable,
        Func<TResult> onIntermediateTable,
        Func<TResult> onIdMappingTable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Table => onTable(),
            _ when this == IntermediateTable => onIntermediateTable(),
            _ when this == IdMappingTable => onIdMappingTable(),
            _ => otherwise(Value)
        };

    public void Match(Action onTable, Action onIntermediateTable, Action onIdMappingTable, Action<string> otherwise)
    {
        if (this == Table) onTable();
        else if (this == IntermediateTable) onIntermediateTable();
        else if (this == IdMappingTable) onIdMappingTable();
        else otherwise(Value);
    }
}
