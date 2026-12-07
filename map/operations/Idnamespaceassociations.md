<!-- Generated file — do not edit; regenerated with the SDK. -->

# Idnamespaceassociations — operations

Accessor: `client.Idnamespaceassociations` · Source: `src/AmazonCleanRooms/Api/Idnamespaceassociations.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIdNamespaceAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `CreateIdNamespaceAssociation(CreateIdNamespaceAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Returns**: `CreateIdNamespaceAssociationOutput`
- **Error**: `ApiException<CreateIdNamespaceAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateIdNamespaceAssociationRequest` | `src/AmazonCleanRooms/Requests/Idnamespaceassociations/CreateIdNamespaceAssociationRequest.cs` |
| `MembershipsIdnamespaceassociationsRequest` | `src/AmazonCleanRooms/Models/MembershipsIdnamespaceassociationsRequest.cs` |
| `CreateIdNamespaceAssociationOutput` | `src/AmazonCleanRooms/Models/CreateIdNamespaceAssociationOutput.cs` |
| `CreateIdNamespaceAssociationError` | `src/AmazonCleanRooms/Errors/CreateIdNamespaceAssociationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCleanRooms/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### DeleteIdNamespaceAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIdNamespaceAssociation(DeleteIdNamespaceAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdNamespaceAssociationIdentifier`, `MembershipIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteIdNamespaceAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIdNamespaceAssociationRequest` | `src/AmazonCleanRooms/Requests/Idnamespaceassociations/DeleteIdNamespaceAssociationRequest.cs` |
| `DeleteIdNamespaceAssociationError` | `src/AmazonCleanRooms/Errors/DeleteIdNamespaceAssociationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### GetCollaborationIdNamespaceAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `GetCollaborationIdNamespaceAssociation(GetCollaborationIdNamespaceAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CollaborationIdentifier`, `IdNamespaceAssociationIdentifier`
- **Returns**: `GetCollaborationIdNamespaceAssociationOutput`
- **Error**: `ApiException<GetCollaborationIdNamespaceAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCollaborationIdNamespaceAssociationRequest` | `src/AmazonCleanRooms/Requests/Idnamespaceassociations/GetCollaborationIdNamespaceAssociationRequest.cs` |
| `GetCollaborationIdNamespaceAssociationOutput` | `src/AmazonCleanRooms/Models/GetCollaborationIdNamespaceAssociationOutput.cs` |
| `GetCollaborationIdNamespaceAssociationError` | `src/AmazonCleanRooms/Errors/GetCollaborationIdNamespaceAssociationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### GetIdNamespaceAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `GetIdNamespaceAssociation(GetIdNamespaceAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdNamespaceAssociationIdentifier`, `MembershipIdentifier`
- **Returns**: `GetIdNamespaceAssociationOutput`
- **Error**: `ApiException<GetIdNamespaceAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIdNamespaceAssociationRequest` | `src/AmazonCleanRooms/Requests/Idnamespaceassociations/GetIdNamespaceAssociationRequest.cs` |
| `GetIdNamespaceAssociationOutput` | `src/AmazonCleanRooms/Models/GetIdNamespaceAssociationOutput.cs` |
| `GetIdNamespaceAssociationError` | `src/AmazonCleanRooms/Errors/GetIdNamespaceAssociationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### ListCollaborationIdNamespaceAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `ListCollaborationIdNamespaceAssociations(ListCollaborationIdNamespaceAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CollaborationIdentifier`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListCollaborationIdNamespaceAssociationsOutput`
- **Error**: `ApiException<ListCollaborationIdNamespaceAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCollaborationIdNamespaceAssociationsRequest` | `src/AmazonCleanRooms/Requests/Idnamespaceassociations/ListCollaborationIdNamespaceAssociationsRequest.cs` |
| `ListCollaborationIdNamespaceAssociationsOutput` | `src/AmazonCleanRooms/Models/ListCollaborationIdNamespaceAssociationsOutput.cs` |
| `ListCollaborationIdNamespaceAssociationsError` | `src/AmazonCleanRooms/Errors/ListCollaborationIdNamespaceAssociationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### ListIdNamespaceAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `ListIdNamespaceAssociations(ListIdNamespaceAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListIdNamespaceAssociationsOutput`
- **Error**: `ApiException<ListIdNamespaceAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIdNamespaceAssociationsRequest` | `src/AmazonCleanRooms/Requests/Idnamespaceassociations/ListIdNamespaceAssociationsRequest.cs` |
| `ListIdNamespaceAssociationsOutput` | `src/AmazonCleanRooms/Models/ListIdNamespaceAssociationsOutput.cs` |
| `ListIdNamespaceAssociationsError` | `src/AmazonCleanRooms/Errors/ListIdNamespaceAssociationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### UpdateIdNamespaceAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateIdNamespaceAssociation(UpdateIdNamespaceAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdNamespaceAssociationIdentifier`, `MembershipIdentifier`
- **Returns**: `UpdateIdNamespaceAssociationOutput`
- **Error**: `ApiException<UpdateIdNamespaceAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateIdNamespaceAssociationRequest` | `src/AmazonCleanRooms/Requests/Idnamespaceassociations/UpdateIdNamespaceAssociationRequest.cs` |
| `MembershipsIdnamespaceassociationsRequestUpdateIdNamespaceAssociation` | `src/AmazonCleanRooms/Models/MembershipsIdnamespaceassociationsRequestUpdateIdNamespaceAssociation.cs` |
| `UpdateIdNamespaceAssociationOutput` | `src/AmazonCleanRooms/Models/UpdateIdNamespaceAssociationOutput.cs` |
| `UpdateIdNamespaceAssociationError` | `src/AmazonCleanRooms/Errors/UpdateIdNamespaceAssociationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

