using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// The schema status reason code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Code>))]
public sealed class Code : OpenStringEnum<Code>
{
    private Code(string value) : base(value)
    {
    }

    public static readonly Code AnalysisRuleMissing = new("ANALYSIS_RULE_MISSING");

    public static readonly Code AnalysisTemplatesNotConfigured = new("ANALYSIS_TEMPLATES_NOT_CONFIGURED");

    public static readonly Code AnalysisProvidersNotConfigured = new("ANALYSIS_PROVIDERS_NOT_CONFIGURED");

    public static readonly Code DifferentialPrivacyPolicyNotConfigured = new(
        "DIFFERENTIAL_PRIVACY_POLICY_NOT_CONFIGURED");

    public static readonly Code IdMappingTableNotPopulated = new("ID_MAPPING_TABLE_NOT_POPULATED");

    public static readonly Code CollaborationAnalysisRuleNotConfigured = new(
        "COLLABORATION_ANALYSIS_RULE_NOT_CONFIGURED");

    public static readonly Code AdditionalAnalysesNotConfigured = new("ADDITIONAL_ANALYSES_NOT_CONFIGURED");

    public static readonly Code ResultReceiversNotConfigured = new("RESULT_RECEIVERS_NOT_CONFIGURED");

    public static readonly Code AdditionalAnalysesNotAllowed = new("ADDITIONAL_ANALYSES_NOT_ALLOWED");

    public static readonly Code ResultReceiversNotAllowed = new("RESULT_RECEIVERS_NOT_ALLOWED");

    public static readonly Code AnalysisRuleTypesNotCompatible = new("ANALYSIS_RULE_TYPES_NOT_COMPATIBLE");

    public static readonly Code IntermediateTableNotPopulated = new("INTERMEDIATE_TABLE_NOT_POPULATED");

    public static readonly Code IntermediateTableAnalysisRuleMissing = new("INTERMEDIATE_TABLE_ANALYSIS_RULE_MISSING");

    public static readonly Code IntermediateTableBaseTableRemoved = new("INTERMEDIATE_TABLE_BASE_TABLE_REMOVED");

    public static readonly Code IntermediateTableInheritedConstraintsViolated = new(
        "INTERMEDIATE_TABLE_INHERITED_CONSTRAINTS_VIOLATED");

    public static readonly Code IntermediateTableDisallowedByDataProvider = new(
        "INTERMEDIATE_TABLE_DISALLOWED_BY_DATA_PROVIDER");

    public static readonly Code IntermediateTableRetentionPeriodExpired = new(
        "INTERMEDIATE_TABLE_RETENTION_PERIOD_EXPIRED");

    public TResult Match<TResult>(Func<TResult> onAnalysisRuleMissing,
        Func<TResult> onAnalysisTemplatesNotConfigured,
        Func<TResult> onAnalysisProvidersNotConfigured,
        Func<TResult> onDifferentialPrivacyPolicyNotConfigured,
        Func<TResult> onIdMappingTableNotPopulated,
        Func<TResult> onCollaborationAnalysisRuleNotConfigured,
        Func<TResult> onAdditionalAnalysesNotConfigured,
        Func<TResult> onResultReceiversNotConfigured,
        Func<TResult> onAdditionalAnalysesNotAllowed,
        Func<TResult> onResultReceiversNotAllowed,
        Func<TResult> onAnalysisRuleTypesNotCompatible,
        Func<TResult> onIntermediateTableNotPopulated,
        Func<TResult> onIntermediateTableAnalysisRuleMissing,
        Func<TResult> onIntermediateTableBaseTableRemoved,
        Func<TResult> onIntermediateTableInheritedConstraintsViolated,
        Func<TResult> onIntermediateTableDisallowedByDataProvider,
        Func<TResult> onIntermediateTableRetentionPeriodExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AnalysisRuleMissing => onAnalysisRuleMissing(),
            _ when this == AnalysisTemplatesNotConfigured => onAnalysisTemplatesNotConfigured(),
            _ when this == AnalysisProvidersNotConfigured => onAnalysisProvidersNotConfigured(),
            _ when this == DifferentialPrivacyPolicyNotConfigured => onDifferentialPrivacyPolicyNotConfigured(),
            _ when this == IdMappingTableNotPopulated => onIdMappingTableNotPopulated(),
            _ when this == CollaborationAnalysisRuleNotConfigured => onCollaborationAnalysisRuleNotConfigured(),
            _ when this == AdditionalAnalysesNotConfigured => onAdditionalAnalysesNotConfigured(),
            _ when this == ResultReceiversNotConfigured => onResultReceiversNotConfigured(),
            _ when this == AdditionalAnalysesNotAllowed => onAdditionalAnalysesNotAllowed(),
            _ when this == ResultReceiversNotAllowed => onResultReceiversNotAllowed(),
            _ when this == AnalysisRuleTypesNotCompatible => onAnalysisRuleTypesNotCompatible(),
            _ when this == IntermediateTableNotPopulated => onIntermediateTableNotPopulated(),
            _ when this == IntermediateTableAnalysisRuleMissing => onIntermediateTableAnalysisRuleMissing(),
            _ when this == IntermediateTableBaseTableRemoved => onIntermediateTableBaseTableRemoved(),
            _ when this ==
                IntermediateTableInheritedConstraintsViolated => onIntermediateTableInheritedConstraintsViolated(),
            _ when this == IntermediateTableDisallowedByDataProvider => onIntermediateTableDisallowedByDataProvider(),
            _ when this == IntermediateTableRetentionPeriodExpired => onIntermediateTableRetentionPeriodExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnalysisRuleMissing,
        Action onAnalysisTemplatesNotConfigured,
        Action onAnalysisProvidersNotConfigured,
        Action onDifferentialPrivacyPolicyNotConfigured,
        Action onIdMappingTableNotPopulated,
        Action onCollaborationAnalysisRuleNotConfigured,
        Action onAdditionalAnalysesNotConfigured,
        Action onResultReceiversNotConfigured,
        Action onAdditionalAnalysesNotAllowed,
        Action onResultReceiversNotAllowed,
        Action onAnalysisRuleTypesNotCompatible,
        Action onIntermediateTableNotPopulated,
        Action onIntermediateTableAnalysisRuleMissing,
        Action onIntermediateTableBaseTableRemoved,
        Action onIntermediateTableInheritedConstraintsViolated,
        Action onIntermediateTableDisallowedByDataProvider,
        Action onIntermediateTableRetentionPeriodExpired,
        Action<string> otherwise)
    {
        if (this == AnalysisRuleMissing) onAnalysisRuleMissing();
        else if (this == AnalysisTemplatesNotConfigured) onAnalysisTemplatesNotConfigured();
        else if (this == AnalysisProvidersNotConfigured) onAnalysisProvidersNotConfigured();
        else if (this == DifferentialPrivacyPolicyNotConfigured) onDifferentialPrivacyPolicyNotConfigured();
        else if (this == IdMappingTableNotPopulated) onIdMappingTableNotPopulated();
        else if (this == CollaborationAnalysisRuleNotConfigured) onCollaborationAnalysisRuleNotConfigured();
        else if (this == AdditionalAnalysesNotConfigured) onAdditionalAnalysesNotConfigured();
        else if (this == ResultReceiversNotConfigured) onResultReceiversNotConfigured();
        else if (this == AdditionalAnalysesNotAllowed) onAdditionalAnalysesNotAllowed();
        else if (this == ResultReceiversNotAllowed) onResultReceiversNotAllowed();
        else if (this == AnalysisRuleTypesNotCompatible) onAnalysisRuleTypesNotCompatible();
        else if (this == IntermediateTableNotPopulated) onIntermediateTableNotPopulated();
        else if (this == IntermediateTableAnalysisRuleMissing) onIntermediateTableAnalysisRuleMissing();
        else if (this == IntermediateTableBaseTableRemoved) onIntermediateTableBaseTableRemoved();
        else if (this ==
            IntermediateTableInheritedConstraintsViolated) onIntermediateTableInheritedConstraintsViolated();
        else if (this == IntermediateTableDisallowedByDataProvider) onIntermediateTableDisallowedByDataProvider();
        else if (this == IntermediateTableRetentionPeriodExpired) onIntermediateTableRetentionPeriodExpired();
        else otherwise(Value);
    }
}
