using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record AccessBudgetsPrivacyTemplateParametersInput
{
    /// <summary>
    /// An array of budget parameters that define the access budget configuration for the privacy template.
    /// </summary>
    [JsonPropertyName("budgetParameters")]
    public required IReadOnlyList<BudgetParameter> BudgetParameters
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource associated with this privacy budget template.
    /// </summary>
    [JsonPropertyName("resourceArn")]
    public required string ResourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AccessBudgetsPrivacyTemplateParametersInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BudgetParameters.ValueEquals(other.BudgetParameters)
            && ResourceArn.ValueEquals(other.ResourceArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BudgetParameters);
        hash.AddValue(ResourceArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
