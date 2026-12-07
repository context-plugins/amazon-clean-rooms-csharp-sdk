using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The type of privacy budget template.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeCollaborationPrivacyBudgetSummary>))]
public sealed class TypeCollaborationPrivacyBudgetSummary : OpenStringEnum<TypeCollaborationPrivacyBudgetSummary>
{
    private TypeCollaborationPrivacyBudgetSummary(string value) : base(value)
    {
    }

    public static readonly TypeCollaborationPrivacyBudgetSummary DifferentialPrivacy = new("DIFFERENTIAL_PRIVACY");

    public static readonly TypeCollaborationPrivacyBudgetSummary AccessBudget = new("ACCESS_BUDGET");

    public TResult Match<TResult>(Func<TResult> onDifferentialPrivacy,
        Func<TResult> onAccessBudget,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DifferentialPrivacy => onDifferentialPrivacy(),
            _ when this == AccessBudget => onAccessBudget(),
            _ => otherwise(Value)
        };

    public void Match(Action onDifferentialPrivacy, Action onAccessBudget, Action<string> otherwise)
    {
        if (this == DifferentialPrivacy) onDifferentialPrivacy();
        else if (this == AccessBudget) onAccessBudget();
        else otherwise(Value);
    }
}
