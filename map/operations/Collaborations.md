<!-- Generated file — do not edit; regenerated with the SDK. -->

# Collaborations — operations

Accessor: `client.Collaborations` · Source: `src/AmazonCleanRooms/Api/Collaborations.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCollaboration

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCollaboration(CreateCollaborationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateCollaborationOutput`
- **Error**: `ApiException<CreateCollaborationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCollaborationRequest` | `src/AmazonCleanRooms/Requests/Collaborations/CreateCollaborationRequest.cs` |
| `CollaborationsRequest` | `src/AmazonCleanRooms/Models/CollaborationsRequest.cs` |
| `CreateCollaborationOutput` | `src/AmazonCleanRooms/Models/CreateCollaborationOutput.cs` |
| `CreateCollaborationError` | `src/AmazonCleanRooms/Errors/CreateCollaborationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCleanRooms/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### DeleteCollaboration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCollaboration(DeleteCollaborationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CollaborationIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteCollaborationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCollaborationRequest` | `src/AmazonCleanRooms/Requests/Collaborations/DeleteCollaborationRequest.cs` |
| `DeleteCollaborationError` | `src/AmazonCleanRooms/Errors/DeleteCollaborationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### GetCollaboration

- **Auth**: `options.Sigv4`
- **Signature**: `GetCollaboration(GetCollaborationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CollaborationIdentifier`
- **Returns**: `GetCollaborationOutput`
- **Error**: `ApiException<GetCollaborationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCollaborationRequest` | `src/AmazonCleanRooms/Requests/Collaborations/GetCollaborationRequest.cs` |
| `GetCollaborationOutput` | `src/AmazonCleanRooms/Models/GetCollaborationOutput.cs` |
| `GetCollaborationError` | `src/AmazonCleanRooms/Errors/GetCollaborationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### ListCollaborations

- **Auth**: `options.Sigv4`
- **Signature**: `ListCollaborations(ListCollaborationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `memberStatus` ← `MemberStatus`
- **Returns**: `ListCollaborationsOutput`
- **Error**: `ApiException<ListCollaborationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCollaborationsRequest` | `src/AmazonCleanRooms/Requests/Collaborations/ListCollaborationsRequest.cs` |
| `ListCollaborationsOutput` | `src/AmazonCleanRooms/Models/ListCollaborationsOutput.cs` |
| `ListCollaborationsError` | `src/AmazonCleanRooms/Errors/ListCollaborationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### UpdateCollaboration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCollaboration(UpdateCollaborationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CollaborationIdentifier`
- **Returns**: `UpdateCollaborationOutput`
- **Error**: `ApiException<UpdateCollaborationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCollaborationRequest` | `src/AmazonCleanRooms/Requests/Collaborations/UpdateCollaborationRequest.cs` |
| `CollaborationsRequestUpdateCollaboration` | `src/AmazonCleanRooms/Models/CollaborationsRequestUpdateCollaboration.cs` |
| `UpdateCollaborationOutput` | `src/AmazonCleanRooms/Models/UpdateCollaborationOutput.cs` |
| `UpdateCollaborationError` | `src/AmazonCleanRooms/Errors/UpdateCollaborationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

