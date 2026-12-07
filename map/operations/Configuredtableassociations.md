<!-- Generated file — do not edit; regenerated with the SDK. -->

# Configuredtableassociations — operations

Accessor: `client.Configuredtableassociations` · Source: `src/AmazonCleanRooms/Api/Configuredtableassociations.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateConfiguredTableAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `CreateConfiguredTableAssociation(CreateConfiguredTableAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Returns**: `CreateConfiguredTableAssociationOutput`
- **Error**: `ApiException<CreateConfiguredTableAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateConfiguredTableAssociationRequest` | `src/AmazonCleanRooms/Requests/Configuredtableassociations/CreateConfiguredTableAssociationRequest.cs` |
| `MembershipsConfiguredTableAssociationsRequest` | `src/AmazonCleanRooms/Models/MembershipsConfiguredTableAssociationsRequest.cs` |
| `CreateConfiguredTableAssociationOutput` | `src/AmazonCleanRooms/Models/CreateConfiguredTableAssociationOutput.cs` |
| `CreateConfiguredTableAssociationError` | `src/AmazonCleanRooms/Errors/CreateConfiguredTableAssociationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCleanRooms/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### DeleteConfiguredTableAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteConfiguredTableAssociation(DeleteConfiguredTableAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfiguredTableAssociationIdentifier`, `MembershipIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteConfiguredTableAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConfiguredTableAssociationRequest` | `src/AmazonCleanRooms/Requests/Configuredtableassociations/DeleteConfiguredTableAssociationRequest.cs` |
| `DeleteConfiguredTableAssociationError` | `src/AmazonCleanRooms/Errors/DeleteConfiguredTableAssociationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### GetConfiguredTableAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `GetConfiguredTableAssociation(GetConfiguredTableAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfiguredTableAssociationIdentifier`, `MembershipIdentifier`
- **Returns**: `GetConfiguredTableAssociationOutput`
- **Error**: `ApiException<GetConfiguredTableAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetConfiguredTableAssociationRequest` | `src/AmazonCleanRooms/Requests/Configuredtableassociations/GetConfiguredTableAssociationRequest.cs` |
| `GetConfiguredTableAssociationOutput` | `src/AmazonCleanRooms/Models/GetConfiguredTableAssociationOutput.cs` |
| `GetConfiguredTableAssociationError` | `src/AmazonCleanRooms/Errors/GetConfiguredTableAssociationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### ListConfiguredTableAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `ListConfiguredTableAssociations(ListConfiguredTableAssociationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListConfiguredTableAssociationsOutput`
- **Error**: `ApiException<ListConfiguredTableAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListConfiguredTableAssociationsRequest` | `src/AmazonCleanRooms/Requests/Configuredtableassociations/ListConfiguredTableAssociationsRequest.cs` |
| `ListConfiguredTableAssociationsOutput` | `src/AmazonCleanRooms/Models/ListConfiguredTableAssociationsOutput.cs` |
| `ListConfiguredTableAssociationsError` | `src/AmazonCleanRooms/Errors/ListConfiguredTableAssociationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### UpdateConfiguredTableAssociation

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateConfiguredTableAssociation(UpdateConfiguredTableAssociationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfiguredTableAssociationIdentifier`, `MembershipIdentifier`
- **Returns**: `UpdateConfiguredTableAssociationOutput`
- **Error**: `ApiException<UpdateConfiguredTableAssociationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConfiguredTableAssociationRequest` | `src/AmazonCleanRooms/Requests/Configuredtableassociations/UpdateConfiguredTableAssociationRequest.cs` |
| `MembershipsConfiguredTableAssociationsRequestUpdateConfiguredTableAssociation` | `src/AmazonCleanRooms/Models/MembershipsConfiguredTableAssociationsRequestUpdateConfiguredTableAssociation.cs` |
| `UpdateConfiguredTableAssociationOutput` | `src/AmazonCleanRooms/Models/UpdateConfiguredTableAssociationOutput.cs` |
| `UpdateConfiguredTableAssociationError` | `src/AmazonCleanRooms/Errors/UpdateConfiguredTableAssociationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

