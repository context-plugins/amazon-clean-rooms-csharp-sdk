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
using AmazonCleanRooms.Requests.Privacybudgettemplates;

namespace AmazonCleanRooms.Api;

public sealed class Privacybudgettemplates
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Privacybudgettemplates(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Privacy Budget Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatePrivacyBudgetTemplateOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreatePrivacyBudgetTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a privacy budget template for a specified collaboration. Each collaboration can have only one privacy budget template. If you need to change the privacy budget template, use the UpdatePrivacyBudgetTemplate operation.
    /// </remarks>
    public Task<CreatePrivacyBudgetTemplateOutput> CreatePrivacyBudgetTemplate(CreatePrivacyBudgetTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/privacybudgettemplates"),
            [new TemplateParam("membershipIdentifier", request.MembershipIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePrivacyBudgetTemplateOutput>(),
            CreatePrivacyBudgetTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Privacy Budget Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeletePrivacyBudgetTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a privacy budget template for a specified collaboration.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeletePrivacyBudgetTemplate(DeletePrivacyBudgetTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/memberships/{membershipIdentifier}/privacybudgettemplates/{privacyBudgetTemplateIdentifier}"),
            [
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
                new TemplateParam("privacyBudgetTemplateIdentifier", request.PrivacyBudgetTemplateIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeletePrivacyBudgetTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Collaboration Privacy Budget Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCollaborationPrivacyBudgetTemplateOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCollaborationPrivacyBudgetTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns details about a specified privacy budget template.
    /// </remarks>
    public Task<GetCollaborationPrivacyBudgetTemplateOutput> GetCollaborationPrivacyBudgetTemplate(GetCollaborationPrivacyBudgetTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/collaborations/{collaborationIdentifier}/privacybudgettemplates/{privacyBudgetTemplateIdentifier}"),
            [
                new TemplateParam("collaborationIdentifier", request.CollaborationIdentifier),
                new TemplateParam("privacyBudgetTemplateIdentifier", request.PrivacyBudgetTemplateIdentifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCollaborationPrivacyBudgetTemplateOutput>(),
            GetCollaborationPrivacyBudgetTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Privacy Budget Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPrivacyBudgetTemplateOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPrivacyBudgetTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns details for a specified privacy budget template.
    /// </remarks>
    public Task<GetPrivacyBudgetTemplateOutput> GetPrivacyBudgetTemplate(GetPrivacyBudgetTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/memberships/{membershipIdentifier}/privacybudgettemplates/{privacyBudgetTemplateIdentifier}"),
            [
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
                new TemplateParam("privacyBudgetTemplateIdentifier", request.PrivacyBudgetTemplateIdentifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPrivacyBudgetTemplateOutput>(),
            GetPrivacyBudgetTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Collaboration Privacy Budget Templates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCollaborationPrivacyBudgetTemplatesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCollaborationPrivacyBudgetTemplatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns an array that summarizes each privacy budget template in a specified collaboration.
    /// </remarks>
    public Task<ListCollaborationPrivacyBudgetTemplatesOutput> ListCollaborationPrivacyBudgetTemplates(ListCollaborationPrivacyBudgetTemplatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/collaborations/{collaborationIdentifier}/privacybudgettemplates"),
            [new TemplateParam("collaborationIdentifier", request.CollaborationIdentifier)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCollaborationPrivacyBudgetTemplatesOutput>(),
            ListCollaborationPrivacyBudgetTemplatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Privacy Budget Templates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPrivacyBudgetTemplatesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPrivacyBudgetTemplatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns detailed information about the privacy budget templates in a specified membership.
    /// </remarks>
    public Task<ListPrivacyBudgetTemplatesOutput> ListPrivacyBudgetTemplates(ListPrivacyBudgetTemplatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/privacybudgettemplates"),
            [new TemplateParam("membershipIdentifier", request.MembershipIdentifier)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPrivacyBudgetTemplatesOutput>(),
            ListPrivacyBudgetTemplatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Privacy Budget Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdatePrivacyBudgetTemplateOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdatePrivacyBudgetTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the privacy budget template for the specified collaboration.
    /// </remarks>
    public Task<UpdatePrivacyBudgetTemplateOutput> UpdatePrivacyBudgetTemplate(UpdatePrivacyBudgetTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/memberships/{membershipIdentifier}/privacybudgettemplates/{privacyBudgetTemplateIdentifier}"),
            [
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
                new TemplateParam("privacyBudgetTemplateIdentifier", request.PrivacyBudgetTemplateIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdatePrivacyBudgetTemplateOutput>(),
            UpdatePrivacyBudgetTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
