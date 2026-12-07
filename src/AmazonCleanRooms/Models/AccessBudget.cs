using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Extensions;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record AccessBudget
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the access budget resource.
    /// </summary>
    [JsonPropertyName("resourceArn")]
    public required string ResourceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Detailed budget information including time bounds, remaining budget, and refresh settings.
    /// </summary>
    [JsonPropertyName("details")]
    public required IReadOnlyList<AccessBudgetDetails> Details
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The total remaining budget across all budget parameters, showing the lower value between the per-period budget and lifetime budget for this access budget. For individual parameter budgets, see remainingBudget.
    /// </summary>
    [JsonPropertyName("aggregateRemainingBudget")]
    public required int AggregateRemainingBudget { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AccessBudget? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceArn.ValueEquals(other.ResourceArn)
            && Details.ValueEquals(other.Details)
            && AggregateRemainingBudget.ValueEquals(other.AggregateRemainingBudget)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceArn);
        hash.AddValue(Details);
        hash.AddValue(AggregateRemainingBudget);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
