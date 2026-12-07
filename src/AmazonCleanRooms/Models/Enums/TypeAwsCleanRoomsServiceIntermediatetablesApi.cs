using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The type of the dependency table.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsCleanRoomsServiceIntermediatetablesApi>))]
public sealed class TypeAwsCleanRoomsServiceIntermediatetablesApi : OpenStringEnum<TypeAwsCleanRoomsServiceIntermediatetablesApi>
{
    private TypeAwsCleanRoomsServiceIntermediatetablesApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsCleanRoomsServiceIntermediatetablesApi Table = new("TABLE");

    public static readonly TypeAwsCleanRoomsServiceIntermediatetablesApi IntermediateTable = new("INTERMEDIATE_TABLE");

    public static readonly TypeAwsCleanRoomsServiceIntermediatetablesApi IdMappingTable = new("ID_MAPPING_TABLE");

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
