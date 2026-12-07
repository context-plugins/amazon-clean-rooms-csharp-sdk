namespace AmazonCleanRooms.Requests.ProtectedQueries;

/// <summary>
/// The inputs of the GetProtectedQuery operation.
/// </summary>
public sealed record GetProtectedQueryRequest
{
    /// <summary>
    /// The identifier for a membership in a protected query instance.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    /// <summary>
    /// The identifier for a protected query instance.
    /// </summary>
    public required string ProtectedQueryIdentifier { get; init; }
}
