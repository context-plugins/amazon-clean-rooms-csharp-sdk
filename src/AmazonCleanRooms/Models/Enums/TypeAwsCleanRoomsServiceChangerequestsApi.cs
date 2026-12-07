using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeAwsCleanRoomsServiceChangerequestsApi>))]
public sealed class TypeAwsCleanRoomsServiceChangerequestsApi : OpenStringEnum<TypeAwsCleanRoomsServiceChangerequestsApi>
{
    private TypeAwsCleanRoomsServiceChangerequestsApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsCleanRoomsServiceChangerequestsApi AddMember = new("ADD_MEMBER");

    public static readonly TypeAwsCleanRoomsServiceChangerequestsApi GrantReceiveResultsAbility = new(
        "GRANT_RECEIVE_RESULTS_ABILITY");

    public static readonly TypeAwsCleanRoomsServiceChangerequestsApi RevokeReceiveResultsAbility = new(
        "REVOKE_RECEIVE_RESULTS_ABILITY");

    public static readonly TypeAwsCleanRoomsServiceChangerequestsApi EditAutoApprovedChangeTypes = new(
        "EDIT_AUTO_APPROVED_CHANGE_TYPES");

    public static readonly TypeAwsCleanRoomsServiceChangerequestsApi AddPayerCandidate = new("ADD_PAYER_CANDIDATE");

    public static readonly TypeAwsCleanRoomsServiceChangerequestsApi RemovePayerCandidate = new(
        "REMOVE_PAYER_CANDIDATE");

    public static readonly TypeAwsCleanRoomsServiceChangerequestsApi GrantCanReceiveModelOutput = new(
        "GRANT_CAN_RECEIVE_MODEL_OUTPUT");

    public static readonly TypeAwsCleanRoomsServiceChangerequestsApi GrantCanReceiveInferenceOutput = new(
        "GRANT_CAN_RECEIVE_INFERENCE_OUTPUT");

    public static readonly TypeAwsCleanRoomsServiceChangerequestsApi RevokeCanReceiveModelOutput = new(
        "REVOKE_CAN_RECEIVE_MODEL_OUTPUT");

    public static readonly TypeAwsCleanRoomsServiceChangerequestsApi RevokeCanReceiveInferenceOutput = new(
        "REVOKE_CAN_RECEIVE_INFERENCE_OUTPUT");

    public static readonly TypeAwsCleanRoomsServiceChangerequestsApi GrantExportQueryAnalysisLogAbility = new(
        "GRANT_EXPORT_QUERY_ANALYSIS_LOG_ABILITY");

    public static readonly TypeAwsCleanRoomsServiceChangerequestsApi RevokeExportQueryAnalysisLogAbility = new(
        "REVOKE_EXPORT_QUERY_ANALYSIS_LOG_ABILITY");

    public TResult Match<TResult>(Func<TResult> onAddMember,
        Func<TResult> onGrantReceiveResultsAbility,
        Func<TResult> onRevokeReceiveResultsAbility,
        Func<TResult> onEditAutoApprovedChangeTypes,
        Func<TResult> onAddPayerCandidate,
        Func<TResult> onRemovePayerCandidate,
        Func<TResult> onGrantCanReceiveModelOutput,
        Func<TResult> onGrantCanReceiveInferenceOutput,
        Func<TResult> onRevokeCanReceiveModelOutput,
        Func<TResult> onRevokeCanReceiveInferenceOutput,
        Func<TResult> onGrantExportQueryAnalysisLogAbility,
        Func<TResult> onRevokeExportQueryAnalysisLogAbility,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AddMember => onAddMember(),
            _ when this == GrantReceiveResultsAbility => onGrantReceiveResultsAbility(),
            _ when this == RevokeReceiveResultsAbility => onRevokeReceiveResultsAbility(),
            _ when this == EditAutoApprovedChangeTypes => onEditAutoApprovedChangeTypes(),
            _ when this == AddPayerCandidate => onAddPayerCandidate(),
            _ when this == RemovePayerCandidate => onRemovePayerCandidate(),
            _ when this == GrantCanReceiveModelOutput => onGrantCanReceiveModelOutput(),
            _ when this == GrantCanReceiveInferenceOutput => onGrantCanReceiveInferenceOutput(),
            _ when this == RevokeCanReceiveModelOutput => onRevokeCanReceiveModelOutput(),
            _ when this == RevokeCanReceiveInferenceOutput => onRevokeCanReceiveInferenceOutput(),
            _ when this == GrantExportQueryAnalysisLogAbility => onGrantExportQueryAnalysisLogAbility(),
            _ when this == RevokeExportQueryAnalysisLogAbility => onRevokeExportQueryAnalysisLogAbility(),
            _ => otherwise(Value)
        };

    public void Match(Action onAddMember,
        Action onGrantReceiveResultsAbility,
        Action onRevokeReceiveResultsAbility,
        Action onEditAutoApprovedChangeTypes,
        Action onAddPayerCandidate,
        Action onRemovePayerCandidate,
        Action onGrantCanReceiveModelOutput,
        Action onGrantCanReceiveInferenceOutput,
        Action onRevokeCanReceiveModelOutput,
        Action onRevokeCanReceiveInferenceOutput,
        Action onGrantExportQueryAnalysisLogAbility,
        Action onRevokeExportQueryAnalysisLogAbility,
        Action<string> otherwise)
    {
        if (this == AddMember) onAddMember();
        else if (this == GrantReceiveResultsAbility) onGrantReceiveResultsAbility();
        else if (this == RevokeReceiveResultsAbility) onRevokeReceiveResultsAbility();
        else if (this == EditAutoApprovedChangeTypes) onEditAutoApprovedChangeTypes();
        else if (this == AddPayerCandidate) onAddPayerCandidate();
        else if (this == RemovePayerCandidate) onRemovePayerCandidate();
        else if (this == GrantCanReceiveModelOutput) onGrantCanReceiveModelOutput();
        else if (this == GrantCanReceiveInferenceOutput) onGrantCanReceiveInferenceOutput();
        else if (this == RevokeCanReceiveModelOutput) onRevokeCanReceiveModelOutput();
        else if (this == RevokeCanReceiveInferenceOutput) onRevokeCanReceiveInferenceOutput();
        else if (this == GrantExportQueryAnalysisLogAbility) onGrantExportQueryAnalysisLogAbility();
        else if (this == RevokeExportQueryAnalysisLogAbility) onRevokeExportQueryAnalysisLogAbility();
        else otherwise(Value);
    }
}
