using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record SchemaTypeProperties
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idMappingTable")]
    public IdMappingTableSchemaTypeProperties? IdMappingTable { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("intermediateTable")]
    public IntermediateTableSchemaTypeProperties? IntermediateTable { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configuredTableAssociation")]
    public ConfiguredTableAssociationSchemaTypeProperties? ConfiguredTableAssociation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
