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
using AmazonCleanRooms.Requests.Idnamespaceassociations;

namespace AmazonCleanRooms.Api;

public sealed class Idnamespaceassociations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Idnamespaceassociations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Id Namespace Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateIdNamespaceAssociationOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateIdNamespaceAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an ID namespace association.
    /// </remarks>
    public Task<CreateIdNamespaceAssociationOutput> CreateIdNamespaceAssociation(CreateIdNamespaceAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/idnamespaceassociations"),
            [new TemplateParam("membershipIdentifier", request.MembershipIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateIdNamespaceAssociationOutput>(),
            CreateIdNamespaceAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Id Namespace Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteIdNamespaceAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an ID namespace association.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteIdNamespaceAssociation(DeleteIdNamespaceAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/memberships/{membershipIdentifier}/idnamespaceassociations/{idNamespaceAssociationIdentifier}"),
            [
                new TemplateParam("idNamespaceAssociationIdentifier", request.IdNamespaceAssociationIdentifier),
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteIdNamespaceAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Collaboration Id Namespace Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCollaborationIdNamespaceAssociationOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCollaborationIdNamespaceAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves an ID namespace association from a specific collaboration.
    /// </remarks>
    public Task<GetCollaborationIdNamespaceAssociationOutput> GetCollaborationIdNamespaceAssociation(GetCollaborationIdNamespaceAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/collaborations/{collaborationIdentifier}/idnamespaceassociations/{idNamespaceAssociationIdentifier}"),
            [
                new TemplateParam("collaborationIdentifier", request.CollaborationIdentifier),
                new TemplateParam("idNamespaceAssociationIdentifier", request.IdNamespaceAssociationIdentifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCollaborationIdNamespaceAssociationOutput>(),
            GetCollaborationIdNamespaceAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Id Namespace Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetIdNamespaceAssociationOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetIdNamespaceAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves an ID namespace association.
    /// </remarks>
    public Task<GetIdNamespaceAssociationOutput> GetIdNamespaceAssociation(GetIdNamespaceAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/memberships/{membershipIdentifier}/idnamespaceassociations/{idNamespaceAssociationIdentifier}"),
            [
                new TemplateParam("idNamespaceAssociationIdentifier", request.IdNamespaceAssociationIdentifier),
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetIdNamespaceAssociationOutput>(),
            GetIdNamespaceAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Collaboration Id Namespace Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCollaborationIdNamespaceAssociationsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCollaborationIdNamespaceAssociationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of the ID namespace associations in a collaboration.
    /// </remarks>
    public Task<ListCollaborationIdNamespaceAssociationsOutput> ListCollaborationIdNamespaceAssociations(ListCollaborationIdNamespaceAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/collaborations/{collaborationIdentifier}/idnamespaceassociations"),
            [new TemplateParam("collaborationIdentifier", request.CollaborationIdentifier)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCollaborationIdNamespaceAssociationsOutput>(),
            ListCollaborationIdNamespaceAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Id Namespace Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListIdNamespaceAssociationsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListIdNamespaceAssociationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of ID namespace associations.
    /// </remarks>
    public Task<ListIdNamespaceAssociationsOutput> ListIdNamespaceAssociations(ListIdNamespaceAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/idnamespaceassociations"),
            [new TemplateParam("membershipIdentifier", request.MembershipIdentifier)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListIdNamespaceAssociationsOutput>(),
            ListIdNamespaceAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Id Namespace Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateIdNamespaceAssociationOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateIdNamespaceAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides the details that are necessary to update an ID namespace association.
    /// </remarks>
    public Task<UpdateIdNamespaceAssociationOutput> UpdateIdNamespaceAssociation(UpdateIdNamespaceAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/memberships/{membershipIdentifier}/idnamespaceassociations/{idNamespaceAssociationIdentifier}"),
            [
                new TemplateParam("idNamespaceAssociationIdentifier", request.IdNamespaceAssociationIdentifier),
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateIdNamespaceAssociationOutput>(),
            UpdateIdNamespaceAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
