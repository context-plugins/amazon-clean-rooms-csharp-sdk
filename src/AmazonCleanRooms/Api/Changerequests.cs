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
using AmazonCleanRooms.Requests.Changerequests;

namespace AmazonCleanRooms.Api;

public sealed class Changerequests
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Changerequests(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Collaboration Change Request
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateCollaborationChangeRequestOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCollaborationChangeRequestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new change request to modify an existing collaboration. This enables post-creation modifications to collaborations through a structured API-driven approach.
    /// </remarks>
    public Task<CreateCollaborationChangeRequestOutput> CreateCollaborationChangeRequest(CreateCollaborationChangeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/collaborations/{collaborationIdentifier}/changeRequests"),
            [new TemplateParam("collaborationIdentifier", request.CollaborationIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCollaborationChangeRequestOutput>(),
            CreateCollaborationChangeRequestError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Collaboration Change Request
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCollaborationChangeRequestOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCollaborationChangeRequestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves detailed information about a specific collaboration change request.
    /// </remarks>
    public Task<GetCollaborationChangeRequestOutput> GetCollaborationChangeRequest(GetCollaborationChangeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/collaborations/{collaborationIdentifier}/changeRequests/{changeRequestIdentifier}"),
            [
                new TemplateParam("collaborationIdentifier", request.CollaborationIdentifier),
                new TemplateParam("changeRequestIdentifier", request.ChangeRequestIdentifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCollaborationChangeRequestOutput>(),
            GetCollaborationChangeRequestError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Collaboration Change Requests
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCollaborationChangeRequestsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCollaborationChangeRequestsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all change requests for a collaboration with pagination support. Returns change requests sorted by creation time.
    /// </remarks>
    public Task<ListCollaborationChangeRequestsOutput> ListCollaborationChangeRequests(ListCollaborationChangeRequestsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/collaborations/{collaborationIdentifier}/changeRequests"),
            [new TemplateParam("collaborationIdentifier", request.CollaborationIdentifier)],
            [
                new Param("status", request.Status),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCollaborationChangeRequestsOutput>(),
            ListCollaborationChangeRequestsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Collaboration Change Request
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateCollaborationChangeRequestOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateCollaborationChangeRequestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing collaboration change request. This operation allows approval actions for pending change requests in collaborations (APPROVE, DENY, CANCEL, COMMIT). For change requests without automatic approval, a member in the collaboration can manually APPROVE or DENY a change request. The collaboration owner can manually CANCEL or COMMIT a change request.
    /// </remarks>
    public Task<UpdateCollaborationChangeRequestOutput> UpdateCollaborationChangeRequest(UpdateCollaborationChangeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/collaborations/{collaborationIdentifier}/changeRequests/{changeRequestIdentifier}"),
            [
                new TemplateParam("collaborationIdentifier", request.CollaborationIdentifier),
                new TemplateParam("changeRequestIdentifier", request.ChangeRequestIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateCollaborationChangeRequestOutput>(),
            UpdateCollaborationChangeRequestError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
