<!-- Generated file — do not edit; regenerated with the SDK. -->

# Configuredaudiencemodelassociations — operations

Accessor: `client.Configuredaudiencemodelassociations` · Source: `src/AmazonCleanRooms/Api/Configuredaudiencemodelassociations.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateConfiguredAudienceModelAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `CreateConfiguredAudienceModelAssociation(CreateConfiguredAudienceModelAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Returns**: `CreateConfiguredAudienceModelAssociationOutput`
- **Error**: `ApiException<CreateConfiguredAudienceModelAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateConfiguredAudienceModelAssociationRequest` | `src/AmazonCleanRooms/Requests/Configuredaudiencemodelassociations/CreateConfiguredAudienceModelAssociationRequest.cs` |
| `MembershipsConfiguredaudiencemodelassociationsRequest` | `src/AmazonCleanRooms/Models/MembershipsConfiguredaudiencemodelassociationsRequest.cs` |
| `CreateConfiguredAudienceModelAssociationOutput` | `src/AmazonCleanRooms/Models/CreateConfiguredAudienceModelAssociationOutput.cs` |
| `CreateConfiguredAudienceModelAssociationError` | `src/AmazonCleanRooms/Errors/CreateConfiguredAudienceModelAssociationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCleanRooms/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### DeleteConfiguredAudienceModelAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteConfiguredAudienceModelAssociation(DeleteConfiguredAudienceModelAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfiguredAudienceModelAssociationIdentifier`, `MembershipIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteConfiguredAudienceModelAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConfiguredAudienceModelAssociationRequest` | `src/AmazonCleanRooms/Requests/Configuredaudiencemodelassociations/DeleteConfiguredAudienceModelAssociationRequest.cs` |
| `DeleteConfiguredAudienceModelAssociationError` | `src/AmazonCleanRooms/Errors/DeleteConfiguredAudienceModelAssociationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### GetCollaborationConfiguredAudienceModelAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `GetCollaborationConfiguredAudienceModelAssociation(GetCollaborationConfiguredAudienceModelAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CollaborationIdentifier`, `ConfiguredAudienceModelAssociationIdentifier`
- **Returns**: `GetCollaborationConfiguredAudienceModelAssociationOutput`
- **Error**: `ApiException<GetCollaborationConfiguredAudienceModelAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCollaborationConfiguredAudienceModelAssociationRequest` | `src/AmazonCleanRooms/Requests/Configuredaudiencemodelassociations/GetCollaborationConfiguredAudienceModelAssociationRequest.cs` |
| `GetCollaborationConfiguredAudienceModelAssociationOutput` | `src/AmazonCleanRooms/Models/GetCollaborationConfiguredAudienceModelAssociationOutput.cs` |
| `GetCollaborationConfiguredAudienceModelAssociationError` | `src/AmazonCleanRooms/Errors/GetCollaborationConfiguredAudienceModelAssociationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### GetConfiguredAudienceModelAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `GetConfiguredAudienceModelAssociation(GetConfiguredAudienceModelAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfiguredAudienceModelAssociationIdentifier`, `MembershipIdentifier`
- **Returns**: `GetConfiguredAudienceModelAssociationOutput`
- **Error**: `ApiException<GetConfiguredAudienceModelAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetConfiguredAudienceModelAssociationRequest` | `src/AmazonCleanRooms/Requests/Configuredaudiencemodelassociations/GetConfiguredAudienceModelAssociationRequest.cs` |
| `GetConfiguredAudienceModelAssociationOutput` | `src/AmazonCleanRooms/Models/GetConfiguredAudienceModelAssociationOutput.cs` |
| `GetConfiguredAudienceModelAssociationError` | `src/AmazonCleanRooms/Errors/GetConfiguredAudienceModelAssociationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### ListCollaborationConfiguredAudienceModelAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `ListCollaborationConfiguredAudienceModelAssociations(ListCollaborationConfiguredAudienceModelAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CollaborationIdentifier`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListCollaborationConfiguredAudienceModelAssociationsOutput`
- **Error**: `ApiException<ListCollaborationConfiguredAudienceModelAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCollaborationConfiguredAudienceModelAssociationsRequest` | `src/AmazonCleanRooms/Requests/Configuredaudiencemodelassociations/ListCollaborationConfiguredAudienceModelAssociationsRequest.cs` |
| `ListCollaborationConfiguredAudienceModelAssociationsOutput` | `src/AmazonCleanRooms/Models/ListCollaborationConfiguredAudienceModelAssociationsOutput.cs` |
| `ListCollaborationConfiguredAudienceModelAssociationsError` | `src/AmazonCleanRooms/Errors/ListCollaborationConfiguredAudienceModelAssociationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### ListConfiguredAudienceModelAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `ListConfiguredAudienceModelAssociations(ListConfiguredAudienceModelAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListConfiguredAudienceModelAssociationsOutput`
- **Error**: `ApiException<ListConfiguredAudienceModelAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListConfiguredAudienceModelAssociationsRequest` | `src/AmazonCleanRooms/Requests/Configuredaudiencemodelassociations/ListConfiguredAudienceModelAssociationsRequest.cs` |
| `ListConfiguredAudienceModelAssociationsOutput` | `src/AmazonCleanRooms/Models/ListConfiguredAudienceModelAssociationsOutput.cs` |
| `ListConfiguredAudienceModelAssociationsError` | `src/AmazonCleanRooms/Errors/ListConfiguredAudienceModelAssociationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### UpdateConfiguredAudienceModelAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateConfiguredAudienceModelAssociation(UpdateConfiguredAudienceModelAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfiguredAudienceModelAssociationIdentifier`, `MembershipIdentifier`
- **Returns**: `UpdateConfiguredAudienceModelAssociationOutput`
- **Error**: `ApiException<UpdateConfiguredAudienceModelAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConfiguredAudienceModelAssociationRequest` | `src/AmazonCleanRooms/Requests/Configuredaudiencemodelassociations/UpdateConfiguredAudienceModelAssociationRequest.cs` |
| `MembershipsConfiguredaudiencemodelassociationsRequestUpdateConfiguredAudienceModelAssociation` | `src/AmazonCleanRooms/Models/MembershipsConfiguredaudiencemodelassociationsRequestUpdateConfiguredAudienceModelAssociation.cs` |
| `UpdateConfiguredAudienceModelAssociationOutput` | `src/AmazonCleanRooms/Models/UpdateConfiguredAudienceModelAssociationOutput.cs` |
| `UpdateConfiguredAudienceModelAssociationError` | `src/AmazonCleanRooms/Errors/UpdateConfiguredAudienceModelAssociationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

