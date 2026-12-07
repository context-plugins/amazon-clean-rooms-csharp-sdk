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
using AmazonCleanRooms.Requests.Analysistemplates;

namespace AmazonCleanRooms.Api;

public sealed class Analysistemplates
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Analysistemplates(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Analysis Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAnalysisTemplateOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAnalysisTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new analysis template.
    /// </remarks>
    public Task<CreateAnalysisTemplateOutput> CreateAnalysisTemplate(CreateAnalysisTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/analysistemplates"),
            [new TemplateParam("membershipIdentifier", request.MembershipIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAnalysisTemplateOutput>(),
            CreateAnalysisTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Analysis Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAnalysisTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an analysis template.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteAnalysisTemplate(DeleteAnalysisTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/analysistemplates/{analysisTemplateIdentifier}"),
            [
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
                new TemplateParam("analysisTemplateIdentifier", request.AnalysisTemplateIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteAnalysisTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Analysis Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAnalysisTemplateOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAnalysisTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves an analysis template.
    /// </remarks>
    public Task<GetAnalysisTemplateOutput> GetAnalysisTemplate(GetAnalysisTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/analysistemplates/{analysisTemplateIdentifier}"),
            [
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
                new TemplateParam("analysisTemplateIdentifier", request.AnalysisTemplateIdentifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAnalysisTemplateOutput>(),
            GetAnalysisTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Collaboration Analysis Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetCollaborationAnalysisTemplateOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCollaborationAnalysisTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves an analysis template within a collaboration.
    /// </remarks>
    public Task<GetCollaborationAnalysisTemplateOutput> GetCollaborationAnalysisTemplate(GetCollaborationAnalysisTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/collaborations/{collaborationIdentifier}/analysistemplates/{analysisTemplateArn}"),
            [
                new TemplateParam("collaborationIdentifier", request.CollaborationIdentifier),
                new TemplateParam("analysisTemplateArn", request.AnalysisTemplateArn),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetCollaborationAnalysisTemplateOutput>(),
            GetCollaborationAnalysisTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Analysis Templates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAnalysisTemplatesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAnalysisTemplatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists analysis templates that the caller owns.
    /// </remarks>
    public Task<ListAnalysisTemplatesOutput> ListAnalysisTemplates(ListAnalysisTemplatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/analysistemplates"),
            [new TemplateParam("membershipIdentifier", request.MembershipIdentifier)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAnalysisTemplatesOutput>(),
            ListAnalysisTemplatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Collaboration Analysis Templates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCollaborationAnalysisTemplatesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCollaborationAnalysisTemplatesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists analysis templates within a collaboration.
    /// </remarks>
    public Task<ListCollaborationAnalysisTemplatesOutput> ListCollaborationAnalysisTemplates(ListCollaborationAnalysisTemplatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/collaborations/{collaborationIdentifier}/analysistemplates"),
            [new TemplateParam("collaborationIdentifier", request.CollaborationIdentifier)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCollaborationAnalysisTemplatesOutput>(),
            ListCollaborationAnalysisTemplatesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Analysis Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAnalysisTemplateOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAnalysisTemplateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the analysis template metadata.
    /// </remarks>
    public Task<UpdateAnalysisTemplateOutput> UpdateAnalysisTemplate(UpdateAnalysisTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/analysistemplates/{analysisTemplateIdentifier}"),
            [
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
                new TemplateParam("analysisTemplateIdentifier", request.AnalysisTemplateIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAnalysisTemplateOutput>(),
            UpdateAnalysisTemplateError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
