using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record MembershipsPrivacybudgettemplatesRequestUpdatePrivacyBudgetTemplate
{
    /// <summary>
    /// Specifies the type of the privacy budget template.
    /// </summary>
    [JsonPropertyName("privacyBudgetType")]
    public required PrivacyBudgetTypeVariantBxxniv PrivacyBudgetType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public PrivacyBudgetTemplateUpdateParameters? Parameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
