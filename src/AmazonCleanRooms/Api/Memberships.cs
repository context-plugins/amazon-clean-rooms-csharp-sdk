using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonCleanRooms.Core;
using AmazonCleanRooms.Core.Exceptions;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Core.Request;
using AmazonCleanRooms.Core.Response;
using AmazonCleanRooms.Errors;
using AmazonCleanRooms.Models;
using AmazonCleanRooms.Requests.Memberships;

namespace AmazonCleanRooms.Api;

public sealed class Memberships
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Memberships(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Membership
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateMembershipOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateMembershipError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a membership for a specific collaboration identifier and joins the collaboration.
    /// </remarks>
    public Task<CreateMembershipOutput> CreateMembership(CreateMembershipRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateMembershipOutput>(),
            CreateMembershipError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Membership
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteMembershipError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a specified membership. All resources under a membership must be deleted.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteMembership(DeleteMembershipRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}"),
            [new TemplateParam("membershipIdentifier", request.MembershipIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteMembershipError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Membership
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetMembershipOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetMembershipError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a specified membership for an identifier.
    /// </remarks>
    public Task<GetMembershipOutput> GetMembership(GetMembershipRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}"),
            [new TemplateParam("membershipIdentifier", request.MembershipIdentifier)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetMembershipOutput>(),
            GetMembershipError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Memberships
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListMembershipsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListMembershipsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all memberships resources within the caller's account.
    /// </remarks>
    public Task<ListMembershipsOutput> ListMemberships(ListMembershipsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("status", request.Status),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListMembershipsOutput>(),
            ListMembershipsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Membership
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateMembershipOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateMembershipError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a membership.
    /// </remarks>
    public Task<UpdateMembershipOutput> UpdateMembership(UpdateMembershipRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}"),
            [new TemplateParam("membershipIdentifier", request.MembershipIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateMembershipOutput>(),
            UpdateMembershipError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
