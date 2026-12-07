using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record BudgetParameter
{
    /// <summary>
    /// The type of budget parameter being configured.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeAwsCleanRoomsServicePrivacybudgettemplatesApi Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The budget allocation amount for this specific parameter.
    /// </summary>
    [JsonPropertyName("budget")]
    public required int Budget { get; init; }

    /// <summary>
    /// Whether this individual budget parameter automatically refreshes when the budget period resets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoRefresh")]
    public AutoRefreshAwsCleanRoomsServicePrivacybudgettemplatesApi? AutoRefresh { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
