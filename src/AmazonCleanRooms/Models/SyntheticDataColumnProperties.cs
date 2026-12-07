using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record SyntheticDataColumnProperties
{
    /// <summary>
    /// The name of the data column as it appears in the dataset.
    /// </summary>
    [JsonPropertyName("columnName")]
    public required string ColumnName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The data type of the column, which determines how the synthetic data generation algorithm processes and synthesizes values for this column.
    /// </summary>
    [JsonPropertyName("columnType")]
    public required ColumnType ColumnType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates if this column contains predictive values that should be treated as target variables in machine learning models. This affects how the synthetic data generation preserves statistical relationships.
    /// </summary>
    [JsonPropertyName("isPredictiveValue")]
    public required bool IsPredictiveValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
