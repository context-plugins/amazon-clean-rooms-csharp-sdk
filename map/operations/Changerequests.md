<!-- Generated file — do not edit; regenerated with the SDK. -->

# Changerequests — operations

Accessor: `client.Changerequests` · Source: `src/AmazonCleanRooms/Api/Changerequests.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCollaborationChangeRequest

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCollaborationChangeRequest(CreateCollaborationChangeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CollaborationIdentifier`
- **Returns**: `CreateCollaborationChangeRequestOutput`
- **Error**: `ApiException<CreateCollaborationChangeRequestError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCollaborationChangeRequest` | `src/AmazonCleanRooms/Requests/Changerequests/CreateCollaborationChangeRequest.cs` |
| `CollaborationsChangeRequestsRequest` | `src/AmazonCleanRooms/Models/CollaborationsChangeRequestsRequest.cs` |
| `CreateCollaborationChangeRequestOutput` | `src/AmazonCleanRooms/Models/CreateCollaborationChangeRequestOutput.cs` |
| `CreateCollaborationChangeRequestError` | `src/AmazonCleanRooms/Errors/CreateCollaborationChangeRequestError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCleanRooms/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### GetCollaborationChangeRequest

- **Auth**: `options.Sigv4`
- **Signature**: `GetCollaborationChangeRequest(GetCollaborationChangeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CollaborationIdentifier`, `ChangeRequestIdentifier`
- **Returns**: `GetCollaborationChangeRequestOutput`
- **Error**: `ApiException<GetCollaborationChangeRequestError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCollaborationChangeRequest` | `src/AmazonCleanRooms/Requests/Changerequests/GetCollaborationChangeRequest.cs` |
| `GetCollaborationChangeRequestOutput` | `src/AmazonCleanRooms/Models/GetCollaborationChangeRequestOutput.cs` |
| `GetCollaborationChangeRequestError` | `src/AmazonCleanRooms/Errors/GetCollaborationChangeRequestError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### ListCollaborationChangeRequests

- **Auth**: `options.Sigv4`
- **Signature**: `ListCollaborationChangeRequests(ListCollaborationChangeRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CollaborationIdentifier`
- **Query params (wire ← C#)**: `status` ← `Status`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListCollaborationChangeRequestsOutput`
- **Error**: `ApiException<ListCollaborationChangeRequestsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCollaborationChangeRequestsRequest` | `src/AmazonCleanRooms/Requests/Changerequests/ListCollaborationChangeRequestsRequest.cs` |
| `StatusListCollaborationChangeRequests` | `src/AmazonCleanRooms/Models/Enums/StatusListCollaborationChangeRequests.cs` |
| `ListCollaborationChangeRequestsOutput` | `src/AmazonCleanRooms/Models/ListCollaborationChangeRequestsOutput.cs` |
| `ListCollaborationChangeRequestsError` | `src/AmazonCleanRooms/Errors/ListCollaborationChangeRequestsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### UpdateCollaborationChangeRequest

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCollaborationChangeRequest(UpdateCollaborationChangeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CollaborationIdentifier`, `ChangeRequestIdentifier`
- **Returns**: `UpdateCollaborationChangeRequestOutput`
- **Error**: `ApiException<UpdateCollaborationChangeRequestError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCollaborationChangeRequest` | `src/AmazonCleanRooms/Requests/Changerequests/UpdateCollaborationChangeRequest.cs` |
| `CollaborationsChangeRequestsRequestUpdateCollaborationChangeRequest` | `src/AmazonCleanRooms/Models/CollaborationsChangeRequestsRequestUpdateCollaborationChangeRequest.cs` |
| `UpdateCollaborationChangeRequestOutput` | `src/AmazonCleanRooms/Models/UpdateCollaborationChangeRequestOutput.cs` |
| `UpdateCollaborationChangeRequestError` | `src/AmazonCleanRooms/Errors/UpdateCollaborationChangeRequestError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

