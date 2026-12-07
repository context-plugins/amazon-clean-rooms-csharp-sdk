<!-- Generated file — do not edit; regenerated with the SDK. -->

# ProtectedQueries — operations

Accessor: `client.ProtectedQueries` · Source: `src/AmazonCleanRooms/Api/ProtectedQueries.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetProtectedQuery

- **Auth**: `options.Sigv4`
- **Signature**: `GetProtectedQuery(GetProtectedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`, `ProtectedQueryIdentifier`
- **Returns**: `GetProtectedQueryOutput`
- **Error**: `ApiException<GetProtectedQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetProtectedQueryRequest` | `src/AmazonCleanRooms/Requests/ProtectedQueries/GetProtectedQueryRequest.cs` |
| `GetProtectedQueryOutput` | `src/AmazonCleanRooms/Models/GetProtectedQueryOutput.cs` |
| `GetProtectedQueryError` | `src/AmazonCleanRooms/Errors/GetProtectedQueryError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### ListProtectedQueries

- **Auth**: `options.Sigv4`
- **Signature**: `ListProtectedQueries(ListProtectedQueriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Query params (wire ← C#)**: `status` ← `Status`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListProtectedQueriesOutput`
- **Error**: `ApiException<ListProtectedQueriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProtectedQueriesRequest` | `src/AmazonCleanRooms/Requests/ProtectedQueries/ListProtectedQueriesRequest.cs` |
| `ListProtectedQueriesOutput` | `src/AmazonCleanRooms/Models/ListProtectedQueriesOutput.cs` |
| `ListProtectedQueriesError` | `src/AmazonCleanRooms/Errors/ListProtectedQueriesError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### StartProtectedQuery

- **Auth**: `options.Sigv4`
- **Signature**: `StartProtectedQuery(StartProtectedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Returns**: `StartProtectedQueryOutput`
- **Error**: `ApiException<StartProtectedQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartProtectedQueryRequest` | `src/AmazonCleanRooms/Requests/ProtectedQueries/StartProtectedQueryRequest.cs` |
| `MembershipsProtectedQueriesRequestStartProtectedQuery` | `src/AmazonCleanRooms/Models/MembershipsProtectedQueriesRequestStartProtectedQuery.cs` |
| `StartProtectedQueryOutput` | `src/AmazonCleanRooms/Models/StartProtectedQueryOutput.cs` |
| `StartProtectedQueryError` | `src/AmazonCleanRooms/Errors/StartProtectedQueryError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCleanRooms/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### UpdateProtectedQuery

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateProtectedQuery(UpdateProtectedQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`, `ProtectedQueryIdentifier`
- **Returns**: `UpdateProtectedQueryOutput`
- **Error**: `ApiException<UpdateProtectedQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateProtectedQueryRequest` | `src/AmazonCleanRooms/Requests/ProtectedQueries/UpdateProtectedQueryRequest.cs` |
| `MembershipsProtectedQueriesRequest` | `src/AmazonCleanRooms/Models/MembershipsProtectedQueriesRequest.cs` |
| `UpdateProtectedQueryOutput` | `src/AmazonCleanRooms/Models/UpdateProtectedQueryOutput.cs` |
| `UpdateProtectedQueryError` | `src/AmazonCleanRooms/Errors/UpdateProtectedQueryError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

