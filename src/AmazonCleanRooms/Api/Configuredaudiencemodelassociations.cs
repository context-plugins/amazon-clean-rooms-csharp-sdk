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
using AmazonCleanRooms.Requests.Configuredaudiencemodelassociations;

namespace AmazonCleanRooms.Api;

public sealed class Configuredaudiencemodelassociations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Configuredaudiencemodelassociations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Configured Audience Model Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateConfiguredAudienceModelAssociationOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateConfiguredAudienceModelAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides the details necessary to create a configured audience model association.
    /// </remarks>
    public Task<CreateConfiguredAudienceModelAssociationOutput> CreateConfiguredAudienceModelAssociation(CreateConfiguredAudienceModelAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/configuredaudiencemodelassociations"),
            [new TemplateParam("membershipIdentifier", request.MembershipIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateConfiguredAudienceModelAssociationOutput>(),
            CreateConfiguredAudienceModelAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Configured Audience Model Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteConfiguredAudienceModelAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides the information necessary to delete a configured audience model association.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteConfiguredAudienceModelAssociation(DeleteConfiguredAudienceModelAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/memberships/{membershipIdentifier}/configuredaudiencemodelassociations/{configuredAudienceModelAssociationIdentifier}"),
            [
                new TemplateParam(
                    "configuredAudienceModelAssociationIdentifier",
                    request.ConfiguredAudienceModelAssociationIdentifier),
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteConfiguredAudienceModelAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Collaboration Configured Audience Model Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCollaborationConfiguredAudienceModelAssociationOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCollaborationConfiguredAudienceModelAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a configured audience model association within a collaboration.
    /// </remarks>
    public Task<GetCollaborationConfiguredAudienceModelAssociationOutput> GetCollaborationConfiguredAudienceModelAssociation(GetCollaborationConfiguredAudienceModelAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/collaborations/{collaborationIdentifier}/configuredaudiencemodelassociations/{configuredAudienceModelAssociationIdentifier}"),
            [
                new TemplateParam("collaborationIdentifier", request.CollaborationIdentifier),
                new TemplateParam(
                    "configuredAudienceModelAssociationIdentifier",
                    request.ConfiguredAudienceModelAssociationIdentifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCollaborationConfiguredAudienceModelAssociationOutput>(),
            GetCollaborationConfiguredAudienceModelAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Configured Audience Model Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetConfiguredAudienceModelAssociationOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetConfiguredAudienceModelAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a configured audience model association.
    /// </remarks>
    public Task<GetConfiguredAudienceModelAssociationOutput> GetConfiguredAudienceModelAssociation(GetConfiguredAudienceModelAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/memberships/{membershipIdentifier}/configuredaudiencemodelassociations/{configuredAudienceModelAssociationIdentifier}"),
            [
                new TemplateParam(
                    "configuredAudienceModelAssociationIdentifier",
                    request.ConfiguredAudienceModelAssociationIdentifier),
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetConfiguredAudienceModelAssociationOutput>(),
            GetConfiguredAudienceModelAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Collaboration Configured Audience Model Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCollaborationConfiguredAudienceModelAssociationsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCollaborationConfiguredAudienceModelAssociationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists configured audience model associations within a collaboration.
    /// </remarks>
    public Task<ListCollaborationConfiguredAudienceModelAssociationsOutput> ListCollaborationConfiguredAudienceModelAssociations(ListCollaborationConfiguredAudienceModelAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/collaborations/{collaborationIdentifier}/configuredaudiencemodelassociations"),
            [new TemplateParam("collaborationIdentifier", request.CollaborationIdentifier)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCollaborationConfiguredAudienceModelAssociationsOutput>(),
            ListCollaborationConfiguredAudienceModelAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Configured Audience Model Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListConfiguredAudienceModelAssociationsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListConfiguredAudienceModelAssociationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists information about requested configured audience model associations.
    /// </remarks>
    public Task<ListConfiguredAudienceModelAssociationsOutput> ListConfiguredAudienceModelAssociations(ListConfiguredAudienceModelAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/configuredaudiencemodelassociations"),
            [new TemplateParam("membershipIdentifier", request.MembershipIdentifier)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListConfiguredAudienceModelAssociationsOutput>(),
            ListConfiguredAudienceModelAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Configured Audience Model Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateConfiguredAudienceModelAssociationOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateConfiguredAudienceModelAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides the details necessary to update a configured audience model association.
    /// </remarks>
    public Task<UpdateConfiguredAudienceModelAssociationOutput> UpdateConfiguredAudienceModelAssociation(UpdateConfiguredAudienceModelAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/memberships/{membershipIdentifier}/configuredaudiencemodelassociations/{configuredAudienceModelAssociationIdentifier}"),
            [
                new TemplateParam(
                    "configuredAudienceModelAssociationIdentifier",
                    request.ConfiguredAudienceModelAssociationIdentifier),
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateConfiguredAudienceModelAssociationOutput>(),
            UpdateConfiguredAudienceModelAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
