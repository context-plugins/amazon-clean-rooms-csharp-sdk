<!-- Generated file — do not edit; regenerated with the SDK. -->

# Analysistemplates — operations

Accessor: `client.Analysistemplates` · Source: `src/AmazonCleanRooms/Api/Analysistemplates.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAnalysisTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAnalysisTemplate(CreateAnalysisTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Returns**: `CreateAnalysisTemplateOutput`
- **Error**: `ApiException<CreateAnalysisTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAnalysisTemplateRequest` | `src/AmazonCleanRooms/Requests/Analysistemplates/CreateAnalysisTemplateRequest.cs` |
| `MembershipsAnalysistemplatesRequest` | `src/AmazonCleanRooms/Models/MembershipsAnalysistemplatesRequest.cs` |
| `CreateAnalysisTemplateOutput` | `src/AmazonCleanRooms/Models/CreateAnalysisTemplateOutput.cs` |
| `CreateAnalysisTemplateError` | `src/AmazonCleanRooms/Errors/CreateAnalysisTemplateError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCleanRooms/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### DeleteAnalysisTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAnalysisTemplate(DeleteAnalysisTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`, `AnalysisTemplateIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteAnalysisTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAnalysisTemplateRequest` | `src/AmazonCleanRooms/Requests/Analysistemplates/DeleteAnalysisTemplateRequest.cs` |
| `DeleteAnalysisTemplateError` | `src/AmazonCleanRooms/Errors/DeleteAnalysisTemplateError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### GetAnalysisTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `GetAnalysisTemplate(GetAnalysisTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`, `AnalysisTemplateIdentifier`
- **Returns**: `GetAnalysisTemplateOutput`
- **Error**: `ApiException<GetAnalysisTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAnalysisTemplateRequest` | `src/AmazonCleanRooms/Requests/Analysistemplates/GetAnalysisTemplateRequest.cs` |
| `GetAnalysisTemplateOutput` | `src/AmazonCleanRooms/Models/GetAnalysisTemplateOutput.cs` |
| `GetAnalysisTemplateError` | `src/AmazonCleanRooms/Errors/GetAnalysisTemplateError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### GetCollaborationAnalysisTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `GetCollaborationAnalysisTemplate(GetCollaborationAnalysisTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CollaborationIdentifier`, `AnalysisTemplateArn`
- **Returns**: `GetCollaborationAnalysisTemplateOutput`
- **Error**: `ApiException<GetCollaborationAnalysisTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCollaborationAnalysisTemplateRequest` | `src/AmazonCleanRooms/Requests/Analysistemplates/GetCollaborationAnalysisTemplateRequest.cs` |
| `GetCollaborationAnalysisTemplateOutput` | `src/AmazonCleanRooms/Models/GetCollaborationAnalysisTemplateOutput.cs` |
| `GetCollaborationAnalysisTemplateError` | `src/AmazonCleanRooms/Errors/GetCollaborationAnalysisTemplateError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### ListAnalysisTemplates

- **Auth**: `options.Sigv4`
- **Signature**: `ListAnalysisTemplates(ListAnalysisTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListAnalysisTemplatesOutput`
- **Error**: `ApiException<ListAnalysisTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAnalysisTemplatesRequest` | `src/AmazonCleanRooms/Requests/Analysistemplates/ListAnalysisTemplatesRequest.cs` |
| `ListAnalysisTemplatesOutput` | `src/AmazonCleanRooms/Models/ListAnalysisTemplatesOutput.cs` |
| `ListAnalysisTemplatesError` | `src/AmazonCleanRooms/Errors/ListAnalysisTemplatesError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### ListCollaborationAnalysisTemplates

- **Auth**: `options.Sigv4`
- **Signature**: `ListCollaborationAnalysisTemplates(ListCollaborationAnalysisTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CollaborationIdentifier`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListCollaborationAnalysisTemplatesOutput`
- **Error**: `ApiException<ListCollaborationAnalysisTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCollaborationAnalysisTemplatesRequest` | `src/AmazonCleanRooms/Requests/Analysistemplates/ListCollaborationAnalysisTemplatesRequest.cs` |
| `ListCollaborationAnalysisTemplatesOutput` | `src/AmazonCleanRooms/Models/ListCollaborationAnalysisTemplatesOutput.cs` |
| `ListCollaborationAnalysisTemplatesError` | `src/AmazonCleanRooms/Errors/ListCollaborationAnalysisTemplatesError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### UpdateAnalysisTemplate

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAnalysisTemplate(UpdateAnalysisTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`, `AnalysisTemplateIdentifier`
- **Returns**: `UpdateAnalysisTemplateOutput`
- **Error**: `ApiException<UpdateAnalysisTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAnalysisTemplateRequest` | `src/AmazonCleanRooms/Requests/Analysistemplates/UpdateAnalysisTemplateRequest.cs` |
| `MembershipsAnalysistemplatesRequestUpdateAnalysisTemplate` | `src/AmazonCleanRooms/Models/MembershipsAnalysistemplatesRequestUpdateAnalysisTemplate.cs` |
| `UpdateAnalysisTemplateOutput` | `src/AmazonCleanRooms/Models/UpdateAnalysisTemplateOutput.cs` |
| `UpdateAnalysisTemplateError` | `src/AmazonCleanRooms/Errors/UpdateAnalysisTemplateError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

