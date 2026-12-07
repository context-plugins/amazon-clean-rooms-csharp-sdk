using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// Specifies whether job logs are enabled for this collaboration. When ENABLED, Clean Rooms logs details about jobs run within this collaboration; those logs can be viewed in Amazon CloudWatch Logs. The default value is DISABLED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<JobLogStatusCollaborationsRequest>))]
public sealed class JobLogStatusCollaborationsRequest : OpenStringEnum<JobLogStatusCollaborationsRequest>
{
    private JobLogStatusCollaborationsRequest(string value) : base(value)
    {
    }

    public static readonly JobLogStatusCollaborationsRequest Enabled = new("ENABLED");

    public static readonly JobLogStatusCollaborationsRequest Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
