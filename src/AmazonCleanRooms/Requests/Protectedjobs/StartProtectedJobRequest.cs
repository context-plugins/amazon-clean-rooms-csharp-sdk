using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Protectedjobs;

/// <summary>
/// The inputs of the StartProtectedJob operation.
/// </summary>
public sealed record StartProtectedJobRequest
{
    /// <summary>
    /// A unique identifier for the membership to run this job against. Currently accepts a membership ID.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    public MembershipsProtectedJobsRequestStartProtectedJob? Body { get; init; }
}
