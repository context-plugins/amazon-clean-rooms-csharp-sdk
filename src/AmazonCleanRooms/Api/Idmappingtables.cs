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
using AmazonCleanRooms.Requests.Idmappingtables;

namespace AmazonCleanRooms.Api;

public sealed class Idmappingtables
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Idmappingtables(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Id Mapping Table
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateIdMappingTableOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateIdMappingTableError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an ID mapping table.
    /// </remarks>
    public Task<CreateIdMappingTableOutput> CreateIdMappingTable(CreateIdMappingTableRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/idmappingtables"),
            [new TemplateParam("membershipIdentifier", request.MembershipIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateIdMappingTableOutput>(),
            CreateIdMappingTableError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Id Mapping Table
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteIdMappingTableError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an ID mapping table.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteIdMappingTable(DeleteIdMappingTableRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/idmappingtables/{idMappingTableIdentifier}"),
            [
                new TemplateParam("idMappingTableIdentifier", request.IdMappingTableIdentifier),
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteIdMappingTableError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Id Mapping Table
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetIdMappingTableOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetIdMappingTableError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves an ID mapping table.
    /// </remarks>
    public Task<GetIdMappingTableOutput> GetIdMappingTable(GetIdMappingTableRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/idmappingtables/{idMappingTableIdentifier}"),
            [
                new TemplateParam("idMappingTableIdentifier", request.IdMappingTableIdentifier),
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetIdMappingTableOutput>(),
            GetIdMappingTableError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Id Mapping Tables
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListIdMappingTablesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListIdMappingTablesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of ID mapping tables.
    /// </remarks>
    public Task<ListIdMappingTablesOutput> ListIdMappingTables(ListIdMappingTablesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/idmappingtables"),
            [new TemplateParam("membershipIdentifier", request.MembershipIdentifier)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListIdMappingTablesOutput>(),
            ListIdMappingTablesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Id Mapping Table
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateIdMappingTableOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateIdMappingTableError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides the details that are necessary to update an ID mapping table.
    /// </remarks>
    public Task<UpdateIdMappingTableOutput> UpdateIdMappingTable(UpdateIdMappingTableRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/idmappingtables/{idMappingTableIdentifier}"),
            [
                new TemplateParam("idMappingTableIdentifier", request.IdMappingTableIdentifier),
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateIdMappingTableOutput>(),
            UpdateIdMappingTableError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
