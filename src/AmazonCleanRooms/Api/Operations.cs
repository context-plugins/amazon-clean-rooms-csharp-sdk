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
using AmazonCleanRooms.Requests.Operations;

namespace AmazonCleanRooms.Api;

public sealed class Operations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Operations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Get Collaboration Analysis Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetCollaborationAnalysisTemplateOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetCollaborationAnalysisTemplateApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves multiple analysis templates within a collaboration by their Amazon Resource Names (ARNs).
    /// </remarks>
    public Task<BatchGetCollaborationAnalysisTemplateOutput> BatchGetCollaborationAnalysisTemplate(BatchGetCollaborationAnalysisTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/collaborations/{collaborationIdentifier}/batch-analysistemplates"),
            [new TemplateParam("collaborationIdentifier", request.CollaborationIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetCollaborationAnalysisTemplateOutput>(),
            BatchGetCollaborationAnalysisTemplateApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Schema
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetSchemaOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetSchemaApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves multiple schemas by their identifiers.
    /// </remarks>
    public Task<BatchGetSchemaOutput> BatchGetSchema(BatchGetSchemaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/collaborations/{collaborationIdentifier}/batch-schema"),
            [new TemplateParam("collaborationIdentifier", request.CollaborationIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetSchemaOutput>(),
            BatchGetSchemaApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Get Schema Analysis Rule
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchGetSchemaAnalysisRuleOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchGetSchemaAnalysisRuleApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves multiple analysis rule schemas.
    /// </remarks>
    public Task<BatchGetSchemaAnalysisRuleOutput> BatchGetSchemaAnalysisRule(BatchGetSchemaAnalysisRuleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/collaborations/{collaborationIdentifier}/batch-schema-analysis-rule"),
            [new TemplateParam("collaborationIdentifier", request.CollaborationIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchGetSchemaAnalysisRuleOutput>(),
            BatchGetSchemaAnalysisRuleApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Member
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteMemberError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes the specified member from a collaboration. The removed member is placed in the Removed status and can't interact with the collaboration. The removed member's data is inaccessible to active members of the collaboration.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteMember(DeleteMemberRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/collaborations/{collaborationIdentifier}/member/{accountId}"),
            [
                new TemplateParam("collaborationIdentifier", request.CollaborationIdentifier),
                new TemplateParam("accountId", request.AccountId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteMemberError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disallow Intermediate Table
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisallowIntermediateTableError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Marks an intermediate table as invalid when it references the caller's base table. The data provider (base table owner) calls this operation, not the intermediate table owner. By default, the operation also marks all descendant intermediate tables as invalid.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DisallowIntermediateTable(DisallowIntermediateTableRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/disallowIntermediateTable"),
            [new TemplateParam("membershipIdentifier", request.MembershipIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisallowIntermediateTableError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Schema
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSchemaOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSchemaError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the schema for a relation within a collaboration.
    /// </remarks>
    public Task<GetSchemaOutput> GetSchema(GetSchemaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/collaborations/{collaborationIdentifier}/schemas/{name}"),
            [
                new TemplateParam("collaborationIdentifier", request.CollaborationIdentifier),
                new TemplateParam("name", request.Name),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSchemaOutput>(),
            GetSchemaError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Collaboration Privacy Budgets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCollaborationPrivacyBudgetsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListCollaborationPrivacyBudgetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns an array that summarizes each privacy budget in a specified collaboration. The summary includes the collaboration ARN, creation time, creating account, and privacy budget details.
    /// </remarks>
    public Task<ListCollaborationPrivacyBudgetsOutput> ListCollaborationPrivacyBudgets(ListCollaborationPrivacyBudgetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/collaborations/{collaborationIdentifier}/privacybudgets"),
            [new TemplateParam("collaborationIdentifier", request.CollaborationIdentifier)],
            [
                new Param("privacyBudgetType", request.PrivacyBudgetType),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("accessBudgetResourceArn", request.AccessBudgetResourceArn),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListCollaborationPrivacyBudgetsOutput>(),
            ListCollaborationPrivacyBudgetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Intermediate Table Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListIntermediateTableVersionsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListIntermediateTableVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the version history of an intermediate table. Each call to PopulateIntermediateTable creates a new version. We recommend using pagination to ensure that the operation returns quickly and successfully.
    /// </remarks>
    public Task<ListIntermediateTableVersionsOutput> ListIntermediateTableVersions(ListIntermediateTableVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/memberships/{membershipIdentifier}/intermediateTables/{intermediateTableIdentifier}/versions"),
            [
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
                new TemplateParam("intermediateTableIdentifier", request.IntermediateTableIdentifier),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListIntermediateTableVersionsOutput>(),
            ListIntermediateTableVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Members
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListMembersOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListMembersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all members within a collaboration.
    /// </remarks>
    public Task<ListMembersOutput> ListMembers(ListMembersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/collaborations/{collaborationIdentifier}/members"),
            [new TemplateParam("collaborationIdentifier", request.CollaborationIdentifier)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListMembersOutput>(),
            ListMembersError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Privacy Budgets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListPrivacyBudgetsOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListPrivacyBudgetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns detailed information about the privacy budgets in a specified membership.
    /// </remarks>
    public Task<ListPrivacyBudgetsOutput> ListPrivacyBudgets(ListPrivacyBudgetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/privacybudgets"),
            [new TemplateParam("membershipIdentifier", request.MembershipIdentifier)],
            [
                new Param("privacyBudgetType", request.PrivacyBudgetType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("accessBudgetResourceArn", request.AccessBudgetResourceArn),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListPrivacyBudgetsOutput>(),
            ListPrivacyBudgetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Schemas
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSchemasOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSchemasError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the schemas for relations within a collaboration.
    /// </remarks>
    public Task<ListSchemasOutput> ListSchemas(ListSchemasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/collaborations/{collaborationIdentifier}/schemas"),
            [new TemplateParam("collaborationIdentifier", request.CollaborationIdentifier)],
            [
                new Param("schemaType", request.SchemaType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSchemasOutput>(),
            ListSchemasError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Populate Id Mapping Table
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PopulateIdMappingTableOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PopulateIdMappingTableError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Defines the information that's necessary to populate an ID mapping table.
    /// </remarks>
    public Task<PopulateIdMappingTableOutput> PopulateIdMappingTable(PopulateIdMappingTableRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/idmappingtables/{idMappingTableIdentifier}/populate"),
            [
                new TemplateParam("idMappingTableIdentifier", request.IdMappingTableIdentifier),
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PopulateIdMappingTableOutput>(),
            PopulateIdMappingTableError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Populate Intermediate Table
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PopulateIntermediateTableOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PopulateIntermediateTableError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Runs the stored query of an intermediate table and makes the results available for querying. Each call creates a new version. Use GetProtectedQuery with the returned analysis ID to track progress. Only the intermediate table owner can call this operation.
    /// </remarks>
    public Task<PopulateIntermediateTableOutput> PopulateIntermediateTable(PopulateIntermediateTableRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/memberships/{membershipIdentifier}/intermediateTables/{intermediateTableIdentifier}/populate"),
            [
                new TemplateParam("intermediateTableIdentifier", request.IntermediateTableIdentifier),
                new TemplateParam("membershipIdentifier", request.MembershipIdentifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PopulateIntermediateTableOutput>(),
            PopulateIntermediateTableError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Preview Privacy Impact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PreviewPrivacyImpactOutput"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PreviewPrivacyImpactError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// An estimate of the number of aggregation functions that the member who can query can run given epsilon and noise parameters.
    /// </remarks>
    public Task<PreviewPrivacyImpactOutput> PreviewPrivacyImpact(PreviewPrivacyImpactRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/memberships/{membershipIdentifier}/previewprivacyimpact"),
            [new TemplateParam("membershipIdentifier", request.MembershipIdentifier)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PreviewPrivacyImpactOutput>(),
            PreviewPrivacyImpactError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
