namespace AmazonCleanRooms.Requests.Protectedjobs;

/// <summary>
/// The inputs of the GetProtectedJob operation.
/// </summary>
public sealed record GetProtectedJobRequest
{
    /// <summary>
    /// The identifier for a membership in a protected job instance.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    /// <summary>
    /// The identifier for the protected job instance.
    /// </summary>
    public required string ProtectedJobIdentifier { get; init; }
}
