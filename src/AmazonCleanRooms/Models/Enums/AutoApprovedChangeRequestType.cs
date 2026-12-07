using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AutoApprovedChangeRequestType>))]
public sealed class AutoApprovedChangeRequestType : OpenStringEnum<AutoApprovedChangeRequestType>
{
    private AutoApprovedChangeRequestType(string value) : base(value)
    {
    }

    public static readonly AutoApprovedChangeRequestType AddMember = new("ADD_MEMBER");

    public static readonly AutoApprovedChangeRequestType GrantReceiveResultsAbility = new(
        "GRANT_RECEIVE_RESULTS_ABILITY");

    public static readonly AutoApprovedChangeRequestType RevokeReceiveResultsAbility = new(
        "REVOKE_RECEIVE_RESULTS_ABILITY");

    public static readonly AutoApprovedChangeRequestType GrantExportQueryAnalysisLogAbility = new(
        "GRANT_EXPORT_QUERY_ANALYSIS_LOG_ABILITY");

    public static readonly AutoApprovedChangeRequestType RevokeExportQueryAnalysisLogAbility = new(
        "REVOKE_EXPORT_QUERY_ANALYSIS_LOG_ABILITY");

    public TResult Match<TResult>(Func<TResult> onAddMember,
        Func<TResult> onGrantReceiveResultsAbility,
        Func<TResult> onRevokeReceiveResultsAbility,
        Func<TResult> onGrantExportQueryAnalysisLogAbility,
        Func<TResult> onRevokeExportQueryAnalysisLogAbility,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AddMember => onAddMember(),
            _ when this == GrantReceiveResultsAbility => onGrantReceiveResultsAbility(),
            _ when this == RevokeReceiveResultsAbility => onRevokeReceiveResultsAbility(),
            _ when this == GrantExportQueryAnalysisLogAbility => onGrantExportQueryAnalysisLogAbility(),
            _ when this == RevokeExportQueryAnalysisLogAbility => onRevokeExportQueryAnalysisLogAbility(),
            _ => otherwise(Value)
        };

    public void Match(Action onAddMember,
        Action onGrantReceiveResultsAbility,
        Action onRevokeReceiveResultsAbility,
        Action onGrantExportQueryAnalysisLogAbility,
        Action onRevokeExportQueryAnalysisLogAbility,
        Action<string> otherwise)
    {
        if (this == AddMember) onAddMember();
        else if (this == GrantReceiveResultsAbility) onGrantReceiveResultsAbility();
        else if (this == RevokeReceiveResultsAbility) onRevokeReceiveResultsAbility();
        else if (this == GrantExportQueryAnalysisLogAbility) onGrantExportQueryAnalysisLogAbility();
        else if (this == RevokeExportQueryAnalysisLogAbility) onRevokeExportQueryAnalysisLogAbility();
        else otherwise(Value);
    }
}
