using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Enum;

namespace AmazonCleanRooms.Models.Enums;

/// <summary>
/// An indicator as to whether query logging has been enabled or disabled for the membership. When ENABLED, Clean Rooms logs details about queries run within this collaboration and those logs can be viewed in Amazon CloudWatch Logs. The default value is DISABLED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QueryLogStatusAwsCleanRoomsServiceMembershipsApi>))]
public sealed class QueryLogStatusAwsCleanRoomsServiceMembershipsApi : OpenStringEnum<QueryLogStatusAwsCleanRoomsServiceMembershipsApi>
{
    private QueryLogStatusAwsCleanRoomsServiceMembershipsApi(string value) : base(value)
    {
    }

    public static readonly QueryLogStatusAwsCleanRoomsServiceMembershipsApi Enabled = new("ENABLED");

    public static readonly QueryLogStatusAwsCleanRoomsServiceMembershipsApi Disabled = new("DISABLED");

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
