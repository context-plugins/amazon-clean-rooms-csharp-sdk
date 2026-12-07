using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record ErrorMessageConfiguration
{
    /// <summary>
    /// The level of detail for error messages returned by the PySpark job. When set to DETAILED, error messages include more information to help troubleshoot issues with your PySpark job. Because this setting may expose sensitive data, it is recommended for development and testing environments.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "DETAILED";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
