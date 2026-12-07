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
using AmazonCleanRooms.Requests.Intermediatetables;

namespace AmazonCleanRooms.Api;

public sealed class Intermediatetables
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Intermediatetables(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Intermediate Table
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateIntermediateTableOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateIntermediateTableError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an intermediate table in a membership. The intermediate table is owned by the member with the CAN_QUERY ability. To populate the table with results, use PopulateIntermediateTable.
    /// </remarks>
    public Task<CreateIntermediateTableOutput> CreateIntermediateTable(CreateIntermediateTableRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/intermediateTables"),
            [new TemplateParam("membershipIdentifier", request.MembershipIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateIntermediateTableOutput>(),
            CreateIntermediateTableError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Intermediate Table
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteIntermediateTableError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an intermediate table. The delete is idempotent. Only the intermediate table owner can call this operation.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteIntermediateTable(DeleteIntermediateTableRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/intermediateTables/{intermediateTableIdentifier}"),
            [
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
                new TemplateParam("intermediateTableIdentifier", request.IntermediateTableIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteIntermediateTableError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Intermediate Table
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetIntermediateTableOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetIntermediateTableError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves an intermediate table. Returns the full details of the intermediate table, including schema, table dependencies, inherited constraints, child resources, and status. Only the intermediate table owner can call this operation.
    /// </remarks>
    public Task<GetIntermediateTableOutput> GetIntermediateTable(GetIntermediateTableRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/intermediateTables/{intermediateTableIdentifier}"),
            [
                new TemplateParam("intermediateTableIdentifier", request.IntermediateTableIdentifier),
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetIntermediateTableOutput>(),
            GetIntermediateTableError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Intermediate Tables
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListIntermediateTablesOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListIntermediateTablesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists intermediate tables owned by the caller in a membership. We recommend using pagination to ensure that the operation returns quickly and successfully.
    /// </remarks>
    public Task<ListIntermediateTablesOutput> ListIntermediateTables(ListIntermediateTablesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/intermediateTables"),
            [new TemplateParam("membershipIdentifier", request.MembershipIdentifier)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListIntermediateTablesOutput>(),
            ListIntermediateTablesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Intermediate Table
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateIntermediateTableOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateIntermediateTableError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an intermediate table. You can update the description, KMS key ARN, and column types of existing columns. Only the intermediate table owner can call this operation.
    /// </remarks>
    public Task<UpdateIntermediateTableOutput> UpdateIntermediateTable(UpdateIntermediateTableRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/intermediateTables/{intermediateTableIdentifier}"),
            [
                new TemplateParam("intermediateTableIdentifier", request.IntermediateTableIdentifier),
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateIntermediateTableOutput>(),
            UpdateIntermediateTableError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
