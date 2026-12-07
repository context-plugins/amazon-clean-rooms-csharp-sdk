<!-- Generated file — do not edit; regenerated with the SDK. -->

# Intermediatetables — operations

Accessor: `client.Intermediatetables` · Source: `src/AmazonCleanRooms/Api/Intermediatetables.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIntermediateTable

- **Auth**: `options.Sigv4`
- **Signature**: `CreateIntermediateTable(CreateIntermediateTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Returns**: `CreateIntermediateTableOutput`
- **Error**: `ApiException<CreateIntermediateTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateIntermediateTableRequest` | `src/AmazonCleanRooms/Requests/Intermediatetables/CreateIntermediateTableRequest.cs` |
| `MembershipsIntermediateTablesRequest` | `src/AmazonCleanRooms/Models/MembershipsIntermediateTablesRequest.cs` |
| `CreateIntermediateTableOutput` | `src/AmazonCleanRooms/Models/CreateIntermediateTableOutput.cs` |
| `CreateIntermediateTableError` | `src/AmazonCleanRooms/Errors/CreateIntermediateTableError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCleanRooms/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### DeleteIntermediateTable

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIntermediateTable(DeleteIntermediateTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`, `IntermediateTableIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteIntermediateTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIntermediateTableRequest` | `src/AmazonCleanRooms/Requests/Intermediatetables/DeleteIntermediateTableRequest.cs` |
| `DeleteIntermediateTableError` | `src/AmazonCleanRooms/Errors/DeleteIntermediateTableError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### GetIntermediateTable

- **Auth**: `options.Sigv4`
- **Signature**: `GetIntermediateTable(GetIntermediateTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IntermediateTableIdentifier`, `MembershipIdentifier`
- **Returns**: `GetIntermediateTableOutput`
- **Error**: `ApiException<GetIntermediateTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIntermediateTableRequest` | `src/AmazonCleanRooms/Requests/Intermediatetables/GetIntermediateTableRequest.cs` |
| `GetIntermediateTableOutput` | `src/AmazonCleanRooms/Models/GetIntermediateTableOutput.cs` |
| `GetIntermediateTableError` | `src/AmazonCleanRooms/Errors/GetIntermediateTableError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### ListIntermediateTables

- **Auth**: `options.Sigv4`
- **Signature**: `ListIntermediateTables(ListIntermediateTablesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListIntermediateTablesOutput`
- **Error**: `ApiException<ListIntermediateTablesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIntermediateTablesRequest` | `src/AmazonCleanRooms/Requests/Intermediatetables/ListIntermediateTablesRequest.cs` |
| `ListIntermediateTablesOutput` | `src/AmazonCleanRooms/Models/ListIntermediateTablesOutput.cs` |
| `ListIntermediateTablesError` | `src/AmazonCleanRooms/Errors/ListIntermediateTablesError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### UpdateIntermediateTable

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateIntermediateTable(UpdateIntermediateTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IntermediateTableIdentifier`, `MembershipIdentifier`
- **Returns**: `UpdateIntermediateTableOutput`
- **Error**: `ApiException<UpdateIntermediateTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateIntermediateTableRequest` | `src/AmazonCleanRooms/Requests/Intermediatetables/UpdateIntermediateTableRequest.cs` |
| `MembershipsIntermediateTablesRequestUpdateIntermediateTable` | `src/AmazonCleanRooms/Models/MembershipsIntermediateTablesRequestUpdateIntermediateTable.cs` |
| `UpdateIntermediateTableOutput` | `src/AmazonCleanRooms/Models/UpdateIntermediateTableOutput.cs` |
| `UpdateIntermediateTableError` | `src/AmazonCleanRooms/Errors/UpdateIntermediateTableError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

