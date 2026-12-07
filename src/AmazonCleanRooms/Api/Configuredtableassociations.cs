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
using AmazonCleanRooms.Requests.Configuredtableassociations;

namespace AmazonCleanRooms.Api;

public sealed class Configuredtableassociations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Configuredtableassociations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Configured Table Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateConfiguredTableAssociationOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateConfiguredTableAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a configured table association. A configured table association links a configured table with a collaboration.
    /// </remarks>
    public Task<CreateConfiguredTableAssociationOutput> CreateConfiguredTableAssociation(CreateConfiguredTableAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/configuredTableAssociations"),
            [new TemplateParam("membershipIdentifier", request.MembershipIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateConfiguredTableAssociationOutput>(),
            CreateConfiguredTableAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Configured Table Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteConfiguredTableAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a configured table association.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteConfiguredTableAssociation(DeleteConfiguredTableAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/memberships/{membershipIdentifier}/configuredTableAssociations/{configuredTableAssociationIdentifier}"),
            [
                new TemplateParam("configuredTableAssociationIdentifier", request.ConfiguredTableAssociationIdentifier),
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteConfiguredTableAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Configured Table Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetConfiguredTableAssociationOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetConfiguredTableAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a configured table association.
    /// </remarks>
    public Task<GetConfiguredTableAssociationOutput> GetConfiguredTableAssociation(GetConfiguredTableAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/memberships/{membershipIdentifier}/configuredTableAssociations/{configuredTableAssociationIdentifier}"),
            [
                new TemplateParam("configuredTableAssociationIdentifier", request.ConfiguredTableAssociationIdentifier),
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetConfiguredTableAssociationOutput>(),
            GetConfiguredTableAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Configured Table Associations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListConfiguredTableAssociationsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListConfiguredTableAssociationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists configured table associations for a membership.
    /// </remarks>
    public Task<ListConfiguredTableAssociationsOutput> ListConfiguredTableAssociations(ListConfiguredTableAssociationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/configuredTableAssociations"),
            [new TemplateParam("membershipIdentifier", request.MembershipIdentifier)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListConfiguredTableAssociationsOutput>(),
            ListConfiguredTableAssociationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Configured Table Association
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateConfiguredTableAssociationOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateConfiguredTableAssociationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a configured table association.
    /// </remarks>
    public Task<UpdateConfiguredTableAssociationOutput> UpdateConfiguredTableAssociation(UpdateConfiguredTableAssociationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/memberships/{membershipIdentifier}/configuredTableAssociations/{configuredTableAssociationIdentifier}"),
            [
                new TemplateParam("configuredTableAssociationIdentifier", request.ConfiguredTableAssociationIdentifier),
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateConfiguredTableAssociationOutput>(),
            UpdateConfiguredTableAssociationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
