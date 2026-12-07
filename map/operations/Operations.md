<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonCleanRooms/Api/Operations.cs` · 14 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchGetCollaborationAnalysisTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetCollaborationAnalysisTemplate(BatchGetCollaborationAnalysisTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CollaborationIdentifier`
- **Returns**: `BatchGetCollaborationAnalysisTemplateOutput`
- **Error**: `ApiException<BatchGetCollaborationAnalysisTemplateApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetCollaborationAnalysisTemplateRequest` | `src/AmazonCleanRooms/Requests/Operations/BatchGetCollaborationAnalysisTemplateRequest.cs` |
| `CollaborationsBatchAnalysistemplatesRequest` | `src/AmazonCleanRooms/Models/CollaborationsBatchAnalysistemplatesRequest.cs` |
| `BatchGetCollaborationAnalysisTemplateOutput` | `src/AmazonCleanRooms/Models/BatchGetCollaborationAnalysisTemplateOutput.cs` |
| `BatchGetCollaborationAnalysisTemplateApiError` | `src/AmazonCleanRooms/Errors/BatchGetCollaborationAnalysisTemplateApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### BatchGetSchema

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetSchema(BatchGetSchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CollaborationIdentifier`
- **Returns**: `BatchGetSchemaOutput`
- **Error**: `ApiException<BatchGetSchemaApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetSchemaRequest` | `src/AmazonCleanRooms/Requests/Operations/BatchGetSchemaRequest.cs` |
| `CollaborationsBatchSchemaRequest` | `src/AmazonCleanRooms/Models/CollaborationsBatchSchemaRequest.cs` |
| `BatchGetSchemaOutput` | `src/AmazonCleanRooms/Models/BatchGetSchemaOutput.cs` |
| `BatchGetSchemaApiError` | `src/AmazonCleanRooms/Errors/BatchGetSchemaApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### BatchGetSchemaAnalysisRule

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetSchemaAnalysisRule(BatchGetSchemaAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CollaborationIdentifier`
- **Returns**: `BatchGetSchemaAnalysisRuleOutput`
- **Error**: `ApiException<BatchGetSchemaAnalysisRuleApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetSchemaAnalysisRuleRequest` | `src/AmazonCleanRooms/Requests/Operations/BatchGetSchemaAnalysisRuleRequest.cs` |
| `CollaborationsBatchSchemaAnalysisRuleRequest` | `src/AmazonCleanRooms/Models/CollaborationsBatchSchemaAnalysisRuleRequest.cs` |
| `BatchGetSchemaAnalysisRuleOutput` | `src/AmazonCleanRooms/Models/BatchGetSchemaAnalysisRuleOutput.cs` |
| `BatchGetSchemaAnalysisRuleApiError` | `src/AmazonCleanRooms/Errors/BatchGetSchemaAnalysisRuleApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### DeleteMember

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteMember(DeleteMemberRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CollaborationIdentifier`, `AccountId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteMemberError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMemberRequest` | `src/AmazonCleanRooms/Requests/Operations/DeleteMemberRequest.cs` |
| `DeleteMemberError` | `src/AmazonCleanRooms/Errors/DeleteMemberError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### DisallowIntermediateTable

- **Auth**: `options.Sigv4`
- **Signature**: `DisallowIntermediateTable(DisallowIntermediateTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DisallowIntermediateTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisallowIntermediateTableRequest` | `src/AmazonCleanRooms/Requests/Operations/DisallowIntermediateTableRequest.cs` |
| `MembershipsDisallowIntermediateTableRequest` | `src/AmazonCleanRooms/Models/MembershipsDisallowIntermediateTableRequest.cs` |
| `DisallowIntermediateTableError` | `src/AmazonCleanRooms/Errors/DisallowIntermediateTableError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### GetSchema

- **Auth**: `options.Sigv4`
- **Signature**: `GetSchema(GetSchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CollaborationIdentifier`, `Name`
- **Returns**: `GetSchemaOutput`
- **Error**: `ApiException<GetSchemaError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSchemaRequest` | `src/AmazonCleanRooms/Requests/Operations/GetSchemaRequest.cs` |
| `GetSchemaOutput` | `src/AmazonCleanRooms/Models/GetSchemaOutput.cs` |
| `GetSchemaError` | `src/AmazonCleanRooms/Errors/GetSchemaError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### ListCollaborationPrivacyBudgets

- **Auth**: `options.Sigv4`
- **Signature**: `ListCollaborationPrivacyBudgets(ListCollaborationPrivacyBudgetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CollaborationIdentifier`, `PrivacyBudgetType`
- **Query params (wire ← C#)**: `privacyBudgetType` ← `PrivacyBudgetType`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `accessBudgetResourceArn` ← `AccessBudgetResourceArn`
- **Returns**: `ListCollaborationPrivacyBudgetsOutput`
- **Error**: `ApiException<ListCollaborationPrivacyBudgetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCollaborationPrivacyBudgetsRequest` | `src/AmazonCleanRooms/Requests/Operations/ListCollaborationPrivacyBudgetsRequest.cs` |
| `PrivacyBudgetType` | `src/AmazonCleanRooms/Models/Enums/PrivacyBudgetType.cs` |
| `ListCollaborationPrivacyBudgetsOutput` | `src/AmazonCleanRooms/Models/ListCollaborationPrivacyBudgetsOutput.cs` |
| `ListCollaborationPrivacyBudgetsError` | `src/AmazonCleanRooms/Errors/ListCollaborationPrivacyBudgetsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### ListIntermediateTableVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListIntermediateTableVersions(ListIntermediateTableVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`, `IntermediateTableIdentifier`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListIntermediateTableVersionsOutput`
- **Error**: `ApiException<ListIntermediateTableVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIntermediateTableVersionsRequest` | `src/AmazonCleanRooms/Requests/Operations/ListIntermediateTableVersionsRequest.cs` |
| `ListIntermediateTableVersionsOutput` | `src/AmazonCleanRooms/Models/ListIntermediateTableVersionsOutput.cs` |
| `ListIntermediateTableVersionsError` | `src/AmazonCleanRooms/Errors/ListIntermediateTableVersionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### ListMembers

- **Auth**: `options.Sigv4`
- **Signature**: `ListMembers(ListMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CollaborationIdentifier`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListMembersOutput`
- **Error**: `ApiException<ListMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMembersRequest` | `src/AmazonCleanRooms/Requests/Operations/ListMembersRequest.cs` |
| `ListMembersOutput` | `src/AmazonCleanRooms/Models/ListMembersOutput.cs` |
| `ListMembersError` | `src/AmazonCleanRooms/Errors/ListMembersError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### ListPrivacyBudgets

- **Auth**: `options.Sigv4`
- **Signature**: `ListPrivacyBudgets(ListPrivacyBudgetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`, `PrivacyBudgetType`
- **Query params (wire ← C#)**: `privacyBudgetType` ← `PrivacyBudgetType`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `accessBudgetResourceArn` ← `AccessBudgetResourceArn`
- **Returns**: `ListPrivacyBudgetsOutput`
- **Error**: `ApiException<ListPrivacyBudgetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPrivacyBudgetsRequest` | `src/AmazonCleanRooms/Requests/Operations/ListPrivacyBudgetsRequest.cs` |
| `PrivacyBudgetType` | `src/AmazonCleanRooms/Models/Enums/PrivacyBudgetType.cs` |
| `ListPrivacyBudgetsOutput` | `src/AmazonCleanRooms/Models/ListPrivacyBudgetsOutput.cs` |
| `ListPrivacyBudgetsError` | `src/AmazonCleanRooms/Errors/ListPrivacyBudgetsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### ListSchemas

- **Auth**: `options.Sigv4`
- **Signature**: `ListSchemas(ListSchemasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CollaborationIdentifier`
- **Query params (wire ← C#)**: `schemaType` ← `SchemaType`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListSchemasOutput`
- **Error**: `ApiException<ListSchemasError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSchemasRequest` | `src/AmazonCleanRooms/Requests/Operations/ListSchemasRequest.cs` |
| `SchemaType` | `src/AmazonCleanRooms/Models/Enums/SchemaType.cs` |
| `ListSchemasOutput` | `src/AmazonCleanRooms/Models/ListSchemasOutput.cs` |
| `ListSchemasError` | `src/AmazonCleanRooms/Errors/ListSchemasError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### PopulateIdMappingTable

- **Auth**: `options.Sigv4`
- **Signature**: `PopulateIdMappingTable(PopulateIdMappingTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdMappingTableIdentifier`, `MembershipIdentifier`
- **Returns**: `PopulateIdMappingTableOutput`
- **Error**: `ApiException<PopulateIdMappingTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PopulateIdMappingTableRequest` | `src/AmazonCleanRooms/Requests/Operations/PopulateIdMappingTableRequest.cs` |
| `MembershipsIdmappingtablesPopulateRequest` | `src/AmazonCleanRooms/Models/MembershipsIdmappingtablesPopulateRequest.cs` |
| `PopulateIdMappingTableOutput` | `src/AmazonCleanRooms/Models/PopulateIdMappingTableOutput.cs` |
| `PopulateIdMappingTableError` | `src/AmazonCleanRooms/Errors/PopulateIdMappingTableError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCleanRooms/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### PopulateIntermediateTable

- **Auth**: `options.Sigv4`
- **Signature**: `PopulateIntermediateTable(PopulateIntermediateTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IntermediateTableIdentifier`, `MembershipIdentifier`
- **Returns**: `PopulateIntermediateTableOutput`
- **Error**: `ApiException<PopulateIntermediateTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PopulateIntermediateTableRequest` | `src/AmazonCleanRooms/Requests/Operations/PopulateIntermediateTableRequest.cs` |
| `MembershipsIntermediateTablesPopulateRequest` | `src/AmazonCleanRooms/Models/MembershipsIntermediateTablesPopulateRequest.cs` |
| `PopulateIntermediateTableOutput` | `src/AmazonCleanRooms/Models/PopulateIntermediateTableOutput.cs` |
| `PopulateIntermediateTableError` | `src/AmazonCleanRooms/Errors/PopulateIntermediateTableError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCleanRooms/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### PreviewPrivacyImpact

- **Auth**: `options.Sigv4`
- **Signature**: `PreviewPrivacyImpact(PreviewPrivacyImpactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Returns**: `PreviewPrivacyImpactOutput`
- **Error**: `ApiException<PreviewPrivacyImpactError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PreviewPrivacyImpactRequest` | `src/AmazonCleanRooms/Requests/Operations/PreviewPrivacyImpactRequest.cs` |
| `MembershipsPreviewprivacyimpactRequest` | `src/AmazonCleanRooms/Models/MembershipsPreviewprivacyimpactRequest.cs` |
| `PreviewPrivacyImpactOutput` | `src/AmazonCleanRooms/Models/PreviewPrivacyImpactOutput.cs` |
| `PreviewPrivacyImpactError` | `src/AmazonCleanRooms/Errors/PreviewPrivacyImpactError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

