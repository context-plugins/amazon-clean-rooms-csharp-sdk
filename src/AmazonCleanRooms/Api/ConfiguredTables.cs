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
using AmazonCleanRooms.Requests.ConfiguredTables;

namespace AmazonCleanRooms.Api;

public sealed class ConfiguredTables
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal ConfiguredTables(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Configured Table
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateConfiguredTableOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateConfiguredTableError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new configured table resource.
    /// </remarks>
    public Task<CreateConfiguredTableOutput> CreateConfiguredTable(CreateConfiguredTableRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/configuredTables"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateConfiguredTableOutput>(),
            CreateConfiguredTableError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Configured Table
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteConfiguredTableError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a configured table.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteConfiguredTable(DeleteConfiguredTableRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/configuredTables/{configuredTableIdentifier}"),
            [new TemplateParam("configuredTableIdentifier", request.ConfiguredTableIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteConfiguredTableError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Configured Table
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetConfiguredTableOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetConfiguredTableError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a configured table.
    /// </remarks>
    public Task<GetConfiguredTableOutput> GetConfiguredTable(GetConfiguredTableRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/configuredTables/{configuredTableIdentifier}"),
            [new TemplateParam("configuredTableIdentifier", request.ConfiguredTableIdentifier)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetConfiguredTableOutput>(),
            GetConfiguredTableError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Configured Tables
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListConfiguredTablesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListConfiguredTablesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists configured tables.
    /// </remarks>
    public Task<ListConfiguredTablesOutput> ListConfiguredTables(ListConfiguredTablesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/configuredTables"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListConfiguredTablesOutput>(),
            ListConfiguredTablesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Configured Table
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateConfiguredTableOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateConfiguredTableError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a configured table.
    /// </remarks>
    public Task<UpdateConfiguredTableOutput> UpdateConfiguredTable(UpdateConfiguredTableRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/configuredTables/{configuredTableIdentifier}"),
            [new TemplateParam("configuredTableIdentifier", request.ConfiguredTableIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateConfiguredTableOutput>(),
            UpdateConfiguredTableError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
