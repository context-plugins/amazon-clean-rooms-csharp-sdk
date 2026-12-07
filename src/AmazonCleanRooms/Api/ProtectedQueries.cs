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
using AmazonCleanRooms.Requests.ProtectedQueries;

namespace AmazonCleanRooms.Api;

public sealed class ProtectedQueries
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ProtectedQueries(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Protected Query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetProtectedQueryOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetProtectedQueryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns query processing metadata.
    /// </remarks>
    public Task<GetProtectedQueryOutput> GetProtectedQuery(GetProtectedQueryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/protectedQueries/{protectedQueryIdentifier}"),
            [
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
                new TemplateParam("protectedQueryIdentifier", request.ProtectedQueryIdentifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetProtectedQueryOutput>(),
            GetProtectedQueryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Protected Queries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListProtectedQueriesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListProtectedQueriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists protected queries, sorted by the most recent query.
    /// </remarks>
    public Task<ListProtectedQueriesOutput> ListProtectedQueries(ListProtectedQueriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/protectedQueries"),
            [new TemplateParam("membershipIdentifier", request.MembershipIdentifier)],
            [
                new Param("status", request.Status),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListProtectedQueriesOutput>(),
            ListProtectedQueriesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Protected Query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartProtectedQueryOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartProtectedQueryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a protected query that is started by Clean Rooms.
    /// </remarks>
    public Task<StartProtectedQueryOutput> StartProtectedQuery(StartProtectedQueryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/protectedQueries"),
            [new TemplateParam("membershipIdentifier", request.MembershipIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartProtectedQueryOutput>(),
            StartProtectedQueryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Protected Query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateProtectedQueryOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateProtectedQueryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the processing of a currently running query.
    /// </remarks>
    public Task<UpdateProtectedQueryOutput> UpdateProtectedQuery(UpdateProtectedQueryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/protectedQueries/{protectedQueryIdentifier}"),
            [
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
                new TemplateParam("protectedQueryIdentifier", request.ProtectedQueryIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateProtectedQueryOutput>(),
            UpdateProtectedQueryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
