using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record AccessBudgetsPrivacyTemplateUpdateParameters
{
    /// <summary>
    /// Updated array of budget parameters for the access budget configuration.
    /// </summary>
    [JsonPropertyName("budgetParameters")]
    public required IReadOnlyList<BudgetParameter> BudgetParameters
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AccessBudgetsPrivacyTemplateUpdateParameters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BudgetParameters.ValueEquals(other.BudgetParameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BudgetParameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
