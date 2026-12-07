<!-- Generated file — do not edit; regenerated with the SDK. -->

# Idmappingtables — operations

Accessor: `client.Idmappingtables` · Source: `src/AmazonCleanRooms/Api/Idmappingtables.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIdMappingTable

- **Auth**: `options.Sigv4`
- **Signature**: `CreateIdMappingTable(CreateIdMappingTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Returns**: `CreateIdMappingTableOutput`
- **Error**: `ApiException<CreateIdMappingTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateIdMappingTableRequest` | `src/AmazonCleanRooms/Requests/Idmappingtables/CreateIdMappingTableRequest.cs` |
| `MembershipsIdmappingtablesRequest` | `src/AmazonCleanRooms/Models/MembershipsIdmappingtablesRequest.cs` |
| `CreateIdMappingTableOutput` | `src/AmazonCleanRooms/Models/CreateIdMappingTableOutput.cs` |
| `CreateIdMappingTableError` | `src/AmazonCleanRooms/Errors/CreateIdMappingTableError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCleanRooms/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### DeleteIdMappingTable

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIdMappingTable(DeleteIdMappingTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdMappingTableIdentifier`, `MembershipIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteIdMappingTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIdMappingTableRequest` | `src/AmazonCleanRooms/Requests/Idmappingtables/DeleteIdMappingTableRequest.cs` |
| `DeleteIdMappingTableError` | `src/AmazonCleanRooms/Errors/DeleteIdMappingTableError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### GetIdMappingTable

- **Auth**: `options.Sigv4`
- **Signature**: `GetIdMappingTable(GetIdMappingTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdMappingTableIdentifier`, `MembershipIdentifier`
- **Returns**: `GetIdMappingTableOutput`
- **Error**: `ApiException<GetIdMappingTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIdMappingTableRequest` | `src/AmazonCleanRooms/Requests/Idmappingtables/GetIdMappingTableRequest.cs` |
| `GetIdMappingTableOutput` | `src/AmazonCleanRooms/Models/GetIdMappingTableOutput.cs` |
| `GetIdMappingTableError` | `src/AmazonCleanRooms/Errors/GetIdMappingTableError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### ListIdMappingTables

- **Auth**: `options.Sigv4`
- **Signature**: `ListIdMappingTables(ListIdMappingTablesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListIdMappingTablesOutput`
- **Error**: `ApiException<ListIdMappingTablesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIdMappingTablesRequest` | `src/AmazonCleanRooms/Requests/Idmappingtables/ListIdMappingTablesRequest.cs` |
| `ListIdMappingTablesOutput` | `src/AmazonCleanRooms/Models/ListIdMappingTablesOutput.cs` |
| `ListIdMappingTablesError` | `src/AmazonCleanRooms/Errors/ListIdMappingTablesError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### UpdateIdMappingTable

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateIdMappingTable(UpdateIdMappingTableRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdMappingTableIdentifier`, `MembershipIdentifier`
- **Returns**: `UpdateIdMappingTableOutput`
- **Error**: `ApiException<UpdateIdMappingTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateIdMappingTableRequest` | `src/AmazonCleanRooms/Requests/Idmappingtables/UpdateIdMappingTableRequest.cs` |
| `MembershipsIdmappingtablesRequestUpdateIdMappingTable` | `src/AmazonCleanRooms/Models/MembershipsIdmappingtablesRequestUpdateIdMappingTable.cs` |
| `UpdateIdMappingTableOutput` | `src/AmazonCleanRooms/Models/UpdateIdMappingTableOutput.cs` |
| `UpdateIdMappingTableError` | `src/AmazonCleanRooms/Errors/UpdateIdMappingTableError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

