using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonCleanRooms.Core;
using AmazonCleanRooms.Core.Exceptions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Core.Request;
using AmazonCleanRooms.Core.Response;
using AmazonCleanRooms.Errors;
using AmazonCleanRooms.Models;
using AmazonCleanRooms.Requests.Protectedjobs;

namespace AmazonCleanRooms.Api;

public sealed class Protectedjobs
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Protectedjobs(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Protected Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetProtectedJobOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetProtectedJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns job processing metadata.
    /// </remarks>
    public Task<GetProtectedJobOutput> GetProtectedJob(GetProtectedJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/protectedJobs/{protectedJobIdentifier}"),
            [
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
                new TemplateParam("protectedJobIdentifier", request.ProtectedJobIdentifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetProtectedJobOutput>(),
            GetProtectedJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Protected Jobs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListProtectedJobsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListProtectedJobsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists protected jobs, sorted by most recent job.
    /// </remarks>
    public Task<ListProtectedJobsOutput> ListProtectedJobs(ListProtectedJobsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/protectedJobs"),
            [new TemplateParam("membershipIdentifier", request.MembershipIdentifier)],
            [
                new Param("status", request.Status),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListProtectedJobsOutput>(),
            ListProtectedJobsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Protected Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartProtectedJobOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartProtectedJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a protected job that is started by Clean Rooms.
    /// </remarks>
    public Task<StartProtectedJobOutput> StartProtectedJob(StartProtectedJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/protectedJobs"),
            [new TemplateParam("membershipIdentifier", request.MembershipIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartProtectedJobOutput>(),
            StartProtectedJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Protected Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateProtectedJobOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateProtectedJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the processing of a currently running job.
    /// </remarks>
    public Task<UpdateProtectedJobOutput> UpdateProtectedJob(UpdateProtectedJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/protectedJobs/{protectedJobIdentifier}"),
            [
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
                new TemplateParam("protectedJobIdentifier", request.ProtectedJobIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateProtectedJobOutput>(),
            UpdateProtectedJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
