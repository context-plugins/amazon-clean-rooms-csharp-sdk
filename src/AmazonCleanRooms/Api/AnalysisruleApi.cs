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
using AmazonCleanRooms.Requests.AnalysisruleApi;

namespace AmazonCleanRooms.Api;

public sealed class AnalysisruleApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AnalysisruleApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Configured Table Analysis Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateConfiguredTableAnalysisRuleOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateConfiguredTableAnalysisRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new analysis rule for a configured table. Currently, only one analysis rule can be created for a given configured table.
    /// </remarks>
    public Task<CreateConfiguredTableAnalysisRuleOutput> CreateConfiguredTableAnalysisRule(CreateConfiguredTableAnalysisRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/configuredTables/{configuredTableIdentifier}/analysisRule"),
            [new TemplateParam("configuredTableIdentifier", request.ConfiguredTableIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateConfiguredTableAnalysisRuleOutput>(),
            CreateConfiguredTableAnalysisRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Configured Table Association Analysis Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateConfiguredTableAssociationAnalysisRuleOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateConfiguredTableAssociationAnalysisRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new analysis rule for an associated configured table.
    /// </remarks>
    public Task<CreateConfiguredTableAssociationAnalysisRuleOutput> CreateConfiguredTableAssociationAnalysisRule(CreateConfiguredTableAssociationAnalysisRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/memberships/{membershipIdentifier}/configuredTableAssociations/{configuredTableAssociationIdentifier}/analysisRule"),
            [
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
                new TemplateParam("configuredTableAssociationIdentifier", request.ConfiguredTableAssociationIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateConfiguredTableAssociationAnalysisRuleOutput>(),
            CreateConfiguredTableAssociationAnalysisRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Intermediate Table Analysis Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateIntermediateTableAnalysisRuleOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateIntermediateTableAnalysisRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an analysis rule for an intermediate table. Only the CUSTOM analysis rule type is supported. Only the intermediate table owner can call this operation.
    /// </remarks>
    public Task<CreateIntermediateTableAnalysisRuleOutput> CreateIntermediateTableAnalysisRule(CreateIntermediateTableAnalysisRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/memberships/{membershipIdentifier}/intermediateTables/{intermediateTableIdentifier}/analysisRule"),
            [
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
                new TemplateParam("intermediateTableIdentifier", request.IntermediateTableIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateIntermediateTableAnalysisRuleOutput>(),
            CreateIntermediateTableAnalysisRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Configured Table Analysis Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteConfiguredTableAnalysisRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a configured table analysis rule.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteConfiguredTableAnalysisRule(DeleteConfiguredTableAnalysisRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/configuredTables/{configuredTableIdentifier}/analysisRule/{analysisRuleType}"),
            [
                new TemplateParam("configuredTableIdentifier", request.ConfiguredTableIdentifier),
                new TemplateParam("analysisRuleType", request.AnalysisRuleType),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteConfiguredTableAnalysisRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Configured Table Association Analysis Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteConfiguredTableAssociationAnalysisRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an analysis rule for a configured table association.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteConfiguredTableAssociationAnalysisRule(DeleteConfiguredTableAssociationAnalysisRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/memberships/{membershipIdentifier}/configuredTableAssociations/{configuredTableAssociationIdentifier}/analysisRule/{analysisRuleType}"),
            [
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
                new TemplateParam("configuredTableAssociationIdentifier", request.ConfiguredTableAssociationIdentifier),
                new TemplateParam("analysisRuleType", request.AnalysisRuleType),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteConfiguredTableAssociationAnalysisRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Intermediate Table Analysis Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteIntermediateTableAnalysisRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an analysis rule from an intermediate table. After the analysis rule is deleted, the intermediate table becomes unqueryable until a new analysis rule is attached. Only the intermediate table owner can call this operation.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteIntermediateTableAnalysisRule(DeleteIntermediateTableAnalysisRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/memberships/{membershipIdentifier}/intermediateTables/{intermediateTableIdentifier}/analysisRule/{analysisRuleType}"),
            [
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
                new TemplateParam("intermediateTableIdentifier", request.IntermediateTableIdentifier),
                new TemplateParam("analysisRuleType", request.AnalysisRuleType),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteIntermediateTableAnalysisRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Configured Table Analysis Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetConfiguredTableAnalysisRuleOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetConfiguredTableAnalysisRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a configured table analysis rule.
    /// </remarks>
    public Task<GetConfiguredTableAnalysisRuleOutput> GetConfiguredTableAnalysisRule(GetConfiguredTableAnalysisRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/configuredTables/{configuredTableIdentifier}/analysisRule/{analysisRuleType}"),
            [
                new TemplateParam("configuredTableIdentifier", request.ConfiguredTableIdentifier),
                new TemplateParam("analysisRuleType", request.AnalysisRuleType),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetConfiguredTableAnalysisRuleOutput>(),
            GetConfiguredTableAnalysisRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Configured Table Association Analysis Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetConfiguredTableAssociationAnalysisRuleOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetConfiguredTableAssociationAnalysisRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the analysis rule for a configured table association.
    /// </remarks>
    public Task<GetConfiguredTableAssociationAnalysisRuleOutput> GetConfiguredTableAssociationAnalysisRule(GetConfiguredTableAssociationAnalysisRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/memberships/{membershipIdentifier}/configuredTableAssociations/{configuredTableAssociationIdentifier}/analysisRule/{analysisRuleType}"),
            [
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
                new TemplateParam("configuredTableAssociationIdentifier", request.ConfiguredTableAssociationIdentifier),
                new TemplateParam("analysisRuleType", request.AnalysisRuleType),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetConfiguredTableAssociationAnalysisRuleOutput>(),
            GetConfiguredTableAssociationAnalysisRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Intermediate Table Analysis Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetIntermediateTableAnalysisRuleOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetIntermediateTableAnalysisRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the analysis rule for an intermediate table.
    /// </remarks>
    public Task<GetIntermediateTableAnalysisRuleOutput> GetIntermediateTableAnalysisRule(GetIntermediateTableAnalysisRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/memberships/{membershipIdentifier}/intermediateTables/{intermediateTableIdentifier}/analysisRule/{analysisRuleType}"),
            [
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
                new TemplateParam("intermediateTableIdentifier", request.IntermediateTableIdentifier),
                new TemplateParam("analysisRuleType", request.AnalysisRuleType),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetIntermediateTableAnalysisRuleOutput>(),
            GetIntermediateTableAnalysisRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Schema Analysis Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSchemaAnalysisRuleOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSchemaAnalysisRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a schema analysis rule.
    /// </remarks>
    public Task<GetSchemaAnalysisRuleOutput> GetSchemaAnalysisRule(GetSchemaAnalysisRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/collaborations/{collaborationIdentifier}/schemas/{name}/analysisRule/{type}"),
            [
                new TemplateParam("collaborationIdentifier", request.CollaborationIdentifier),
                new TemplateParam("name", request.Name),
                new TemplateParam("type", request.Type),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSchemaAnalysisRuleOutput>(),
            GetSchemaAnalysisRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Configured Table Analysis Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateConfiguredTableAnalysisRuleOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateConfiguredTableAnalysisRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a configured table analysis rule.
    /// </remarks>
    public Task<UpdateConfiguredTableAnalysisRuleOutput> UpdateConfiguredTableAnalysisRule(UpdateConfiguredTableAnalysisRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/configuredTables/{configuredTableIdentifier}/analysisRule/{analysisRuleType}"),
            [
                new TemplateParam("configuredTableIdentifier", request.ConfiguredTableIdentifier),
                new TemplateParam("analysisRuleType", request.AnalysisRuleType),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateConfiguredTableAnalysisRuleOutput>(),
            UpdateConfiguredTableAnalysisRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Configured Table Association Analysis Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateConfiguredTableAssociationAnalysisRuleOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateConfiguredTableAssociationAnalysisRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the analysis rule for a configured table association.
    /// </remarks>
    public Task<UpdateConfiguredTableAssociationAnalysisRuleOutput> UpdateConfiguredTableAssociationAnalysisRule(UpdateConfiguredTableAssociationAnalysisRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/memberships/{membershipIdentifier}/configuredTableAssociations/{configuredTableAssociationIdentifier}/analysisRule/{analysisRuleType}"),
            [
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
                new TemplateParam("configuredTableAssociationIdentifier", request.ConfiguredTableAssociationIdentifier),
                new TemplateParam("analysisRuleType", request.AnalysisRuleType),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateConfiguredTableAssociationAnalysisRuleOutput>(),
            UpdateConfiguredTableAssociationAnalysisRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Intermediate Table Analysis Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateIntermediateTableAnalysisRuleOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateIntermediateTableAnalysisRuleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the analysis rule policy for an intermediate table. Only the intermediate table owner can call this operation.
    /// </remarks>
    public Task<UpdateIntermediateTableAnalysisRuleOutput> UpdateIntermediateTableAnalysisRule(UpdateIntermediateTableAnalysisRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/memberships/{membershipIdentifier}/intermediateTables/{intermediateTableIdentifier}/analysisRule/{analysisRuleType}"),
            [
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
                new TemplateParam("intermediateTableIdentifier", request.IntermediateTableIdentifier),
                new TemplateParam("analysisRuleType", request.AnalysisRuleType),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateIntermediateTableAnalysisRuleOutput>(),
            UpdateIntermediateTableAnalysisRuleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
