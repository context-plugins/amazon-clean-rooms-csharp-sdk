using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Protectedjobs;

/// <summary>
/// The inputs of the UpdateProtectedJob operation.
/// </summary>
public sealed record UpdateProtectedJobRequest
{
    /// <summary>
    /// The identifier for a member of a protected job instance.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    /// <summary>
    /// The identifier of the protected job to update.
    /// </summary>
    public required string ProtectedJobIdentifier { get; init; }

    public MembershipsProtectedJobsRequest? Body { get; init; }
}
