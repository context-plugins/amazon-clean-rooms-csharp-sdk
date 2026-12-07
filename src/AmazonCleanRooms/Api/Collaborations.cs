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
using AmazonCleanRooms.Requests.Collaborations;

namespace AmazonCleanRooms.Api;

public sealed class Collaborations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Collaborations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Collaboration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateCollaborationOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCollaborationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new collaboration.
    /// </remarks>
    public Task<CreateCollaborationOutput> CreateCollaboration(CreateCollaborationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/collaborations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCollaborationOutput>(),
            CreateCollaborationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Collaboration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCollaborationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a collaboration. It can only be called by the collaboration owner.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteCollaboration(DeleteCollaborationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/collaborations/{collaborationIdentifier}"),
            [new TemplateParam("collaborationIdentifier", request.CollaborationIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteCollaborationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Collaboration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCollaborationOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCollaborationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns metadata about a collaboration.
    /// </remarks>
    public Task<GetCollaborationOutput> GetCollaboration(GetCollaborationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/collaborations/{collaborationIdentifier}"),
            [new TemplateParam("collaborationIdentifier", request.CollaborationIdentifier)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCollaborationOutput>(),
            GetCollaborationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Collaborations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCollaborationsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCollaborationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists collaborations the caller owns, is active in, or has been invited to.
    /// </remarks>
    public Task<ListCollaborationsOutput> ListCollaborations(ListCollaborationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/collaborations"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("memberStatus", request.MemberStatus),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCollaborationsOutput>(),
            ListCollaborationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Collaboration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateCollaborationOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCollaborationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates collaboration metadata and can only be called by the collaboration owner.
    /// </remarks>
    public Task<UpdateCollaborationOutput> UpdateCollaboration(UpdateCollaborationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/collaborations/{collaborationIdentifier}"),
            [new TemplateParam("collaborationIdentifier", request.CollaborationIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateCollaborationOutput>(),
            UpdateCollaborationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
