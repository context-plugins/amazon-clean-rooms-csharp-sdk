<!-- Generated file — do not edit; regenerated with the SDK. -->

# Privacybudgettemplates — operations

Accessor: `client.Privacybudgettemplates` · Source: `src/AmazonCleanRooms/Api/Privacybudgettemplates.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePrivacyBudgetTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePrivacyBudgetTemplate(CreatePrivacyBudgetTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Returns**: `CreatePrivacyBudgetTemplateOutput`
- **Error**: `ApiException<CreatePrivacyBudgetTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePrivacyBudgetTemplateRequest` | `src/AmazonCleanRooms/Requests/Privacybudgettemplates/CreatePrivacyBudgetTemplateRequest.cs` |
| `MembershipsPrivacybudgettemplatesRequest` | `src/AmazonCleanRooms/Models/MembershipsPrivacybudgettemplatesRequest.cs` |
| `CreatePrivacyBudgetTemplateOutput` | `src/AmazonCleanRooms/Models/CreatePrivacyBudgetTemplateOutput.cs` |
| `CreatePrivacyBudgetTemplateError` | `src/AmazonCleanRooms/Errors/CreatePrivacyBudgetTemplateError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCleanRooms/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### DeletePrivacyBudgetTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePrivacyBudgetTemplate(DeletePrivacyBudgetTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`, `PrivacyBudgetTemplateIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeletePrivacyBudgetTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePrivacyBudgetTemplateRequest` | `src/AmazonCleanRooms/Requests/Privacybudgettemplates/DeletePrivacyBudgetTemplateRequest.cs` |
| `DeletePrivacyBudgetTemplateError` | `src/AmazonCleanRooms/Errors/DeletePrivacyBudgetTemplateError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### GetCollaborationPrivacyBudgetTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `GetCollaborationPrivacyBudgetTemplate(GetCollaborationPrivacyBudgetTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CollaborationIdentifier`, `PrivacyBudgetTemplateIdentifier`
- **Returns**: `GetCollaborationPrivacyBudgetTemplateOutput`
- **Error**: `ApiException<GetCollaborationPrivacyBudgetTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCollaborationPrivacyBudgetTemplateRequest` | `src/AmazonCleanRooms/Requests/Privacybudgettemplates/GetCollaborationPrivacyBudgetTemplateRequest.cs` |
| `GetCollaborationPrivacyBudgetTemplateOutput` | `src/AmazonCleanRooms/Models/GetCollaborationPrivacyBudgetTemplateOutput.cs` |
| `GetCollaborationPrivacyBudgetTemplateError` | `src/AmazonCleanRooms/Errors/GetCollaborationPrivacyBudgetTemplateError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### GetPrivacyBudgetTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `GetPrivacyBudgetTemplate(GetPrivacyBudgetTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`, `PrivacyBudgetTemplateIdentifier`
- **Returns**: `GetPrivacyBudgetTemplateOutput`
- **Error**: `ApiException<GetPrivacyBudgetTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPrivacyBudgetTemplateRequest` | `src/AmazonCleanRooms/Requests/Privacybudgettemplates/GetPrivacyBudgetTemplateRequest.cs` |
| `GetPrivacyBudgetTemplateOutput` | `src/AmazonCleanRooms/Models/GetPrivacyBudgetTemplateOutput.cs` |
| `GetPrivacyBudgetTemplateError` | `src/AmazonCleanRooms/Errors/GetPrivacyBudgetTemplateError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### ListCollaborationPrivacyBudgetTemplates

- **Auth**: `options.Sigv4`
- **Signature**: `ListCollaborationPrivacyBudgetTemplates(ListCollaborationPrivacyBudgetTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CollaborationIdentifier`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListCollaborationPrivacyBudgetTemplatesOutput`
- **Error**: `ApiException<ListCollaborationPrivacyBudgetTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCollaborationPrivacyBudgetTemplatesRequest` | `src/AmazonCleanRooms/Requests/Privacybudgettemplates/ListCollaborationPrivacyBudgetTemplatesRequest.cs` |
| `ListCollaborationPrivacyBudgetTemplatesOutput` | `src/AmazonCleanRooms/Models/ListCollaborationPrivacyBudgetTemplatesOutput.cs` |
| `ListCollaborationPrivacyBudgetTemplatesError` | `src/AmazonCleanRooms/Errors/ListCollaborationPrivacyBudgetTemplatesError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### ListPrivacyBudgetTemplates

- **Auth**: `options.Sigv4`
- **Signature**: `ListPrivacyBudgetTemplates(ListPrivacyBudgetTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListPrivacyBudgetTemplatesOutput`
- **Error**: `ApiException<ListPrivacyBudgetTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPrivacyBudgetTemplatesRequest` | `src/AmazonCleanRooms/Requests/Privacybudgettemplates/ListPrivacyBudgetTemplatesRequest.cs` |
| `ListPrivacyBudgetTemplatesOutput` | `src/AmazonCleanRooms/Models/ListPrivacyBudgetTemplatesOutput.cs` |
| `ListPrivacyBudgetTemplatesError` | `src/AmazonCleanRooms/Errors/ListPrivacyBudgetTemplatesError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### UpdatePrivacyBudgetTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePrivacyBudgetTemplate(UpdatePrivacyBudgetTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`, `PrivacyBudgetTemplateIdentifier`
- **Returns**: `UpdatePrivacyBudgetTemplateOutput`
- **Error**: `ApiException<UpdatePrivacyBudgetTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePrivacyBudgetTemplateRequest` | `src/AmazonCleanRooms/Requests/Privacybudgettemplates/UpdatePrivacyBudgetTemplateRequest.cs` |
| `MembershipsPrivacybudgettemplatesRequestUpdatePrivacyBudgetTemplate` | `src/AmazonCleanRooms/Models/MembershipsPrivacybudgettemplatesRequestUpdatePrivacyBudgetTemplate.cs` |
| `UpdatePrivacyBudgetTemplateOutput` | `src/AmazonCleanRooms/Models/UpdatePrivacyBudgetTemplateOutput.cs` |
| `UpdatePrivacyBudgetTemplateError` | `src/AmazonCleanRooms/Errors/UpdatePrivacyBudgetTemplateError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

