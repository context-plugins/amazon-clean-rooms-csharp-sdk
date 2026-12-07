<!-- Generated file — do not edit; regenerated with the SDK. -->

# AnalysisruleApi — operations

Accessor: `client.AnalysisruleApi` · Source: `src/AmazonCleanRooms/Api/AnalysisruleApi.cs` · 13 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateConfiguredTableAnalysisRule

- **Auth**: `options.Sigv4`
- **Signature**: `CreateConfiguredTableAnalysisRule(CreateConfiguredTableAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfiguredTableIdentifier`
- **Returns**: `CreateConfiguredTableAnalysisRuleOutput`
- **Error**: `ApiException<CreateConfiguredTableAnalysisRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateConfiguredTableAnalysisRuleRequest` | `src/AmazonCleanRooms/Requests/AnalysisruleApi/CreateConfiguredTableAnalysisRuleRequest.cs` |
| `ConfiguredTablesAnalysisRuleRequest` | `src/AmazonCleanRooms/Models/ConfiguredTablesAnalysisRuleRequest.cs` |
| `CreateConfiguredTableAnalysisRuleOutput` | `src/AmazonCleanRooms/Models/CreateConfiguredTableAnalysisRuleOutput.cs` |
| `CreateConfiguredTableAnalysisRuleError` | `src/AmazonCleanRooms/Errors/CreateConfiguredTableAnalysisRuleError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCleanRooms/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### CreateConfiguredTableAssociationAnalysisRule

- **Auth**: `options.Sigv4`
- **Signature**: `CreateConfiguredTableAssociationAnalysisRule(CreateConfiguredTableAssociationAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`, `ConfiguredTableAssociationIdentifier`
- **Returns**: `CreateConfiguredTableAssociationAnalysisRuleOutput`
- **Error**: `ApiException<CreateConfiguredTableAssociationAnalysisRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateConfiguredTableAssociationAnalysisRuleRequest` | `src/AmazonCleanRooms/Requests/AnalysisruleApi/CreateConfiguredTableAssociationAnalysisRuleRequest.cs` |
| `MembershipsConfiguredTableAssociationsAnalysisRuleRequest` | `src/AmazonCleanRooms/Models/MembershipsConfiguredTableAssociationsAnalysisRuleRequest.cs` |
| `CreateConfiguredTableAssociationAnalysisRuleOutput` | `src/AmazonCleanRooms/Models/CreateConfiguredTableAssociationAnalysisRuleOutput.cs` |
| `CreateConfiguredTableAssociationAnalysisRuleError` | `src/AmazonCleanRooms/Errors/CreateConfiguredTableAssociationAnalysisRuleError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### CreateIntermediateTableAnalysisRule

- **Auth**: `options.Sigv4`
- **Signature**: `CreateIntermediateTableAnalysisRule(CreateIntermediateTableAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`, `IntermediateTableIdentifier`
- **Returns**: `CreateIntermediateTableAnalysisRuleOutput`
- **Error**: `ApiException<CreateIntermediateTableAnalysisRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateIntermediateTableAnalysisRuleRequest` | `src/AmazonCleanRooms/Requests/AnalysisruleApi/CreateIntermediateTableAnalysisRuleRequest.cs` |
| `MembershipsIntermediateTablesAnalysisRuleRequest` | `src/AmazonCleanRooms/Models/MembershipsIntermediateTablesAnalysisRuleRequest.cs` |
| `CreateIntermediateTableAnalysisRuleOutput` | `src/AmazonCleanRooms/Models/CreateIntermediateTableAnalysisRuleOutput.cs` |
| `CreateIntermediateTableAnalysisRuleError` | `src/AmazonCleanRooms/Errors/CreateIntermediateTableAnalysisRuleError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCleanRooms/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### DeleteConfiguredTableAnalysisRule

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteConfiguredTableAnalysisRule(DeleteConfiguredTableAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfiguredTableIdentifier`, `AnalysisRuleType`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteConfiguredTableAnalysisRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConfiguredTableAnalysisRuleRequest` | `src/AmazonCleanRooms/Requests/AnalysisruleApi/DeleteConfiguredTableAnalysisRuleRequest.cs` |
| `AnalysisRuleTypeVariantUrhsjb` | `src/AmazonCleanRooms/Models/Enums/AnalysisRuleTypeVariantUrhsjb.cs` |
| `DeleteConfiguredTableAnalysisRuleError` | `src/AmazonCleanRooms/Errors/DeleteConfiguredTableAnalysisRuleError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### DeleteConfiguredTableAssociationAnalysisRule

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteConfiguredTableAssociationAnalysisRule(DeleteConfiguredTableAssociationAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`, `ConfiguredTableAssociationIdentifier`, `AnalysisRuleType`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteConfiguredTableAssociationAnalysisRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConfiguredTableAssociationAnalysisRuleRequest` | `src/AmazonCleanRooms/Requests/AnalysisruleApi/DeleteConfiguredTableAssociationAnalysisRuleRequest.cs` |
| `AnalysisRuleTypeVariantUrhsjb` | `src/AmazonCleanRooms/Models/Enums/AnalysisRuleTypeVariantUrhsjb.cs` |
| `DeleteConfiguredTableAssociationAnalysisRuleError` | `src/AmazonCleanRooms/Errors/DeleteConfiguredTableAssociationAnalysisRuleError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### DeleteIntermediateTableAnalysisRule

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIntermediateTableAnalysisRule(DeleteIntermediateTableAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`, `IntermediateTableIdentifier`, `AnalysisRuleType`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteIntermediateTableAnalysisRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIntermediateTableAnalysisRuleRequest` | `src/AmazonCleanRooms/Requests/AnalysisruleApi/DeleteIntermediateTableAnalysisRuleRequest.cs` |
| `AnalysisRuleTypeWithoutAggregation` | `src/AmazonCleanRooms/Models/Enums/AnalysisRuleTypeWithoutAggregation.cs` |
| `DeleteIntermediateTableAnalysisRuleError` | `src/AmazonCleanRooms/Errors/DeleteIntermediateTableAnalysisRuleError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### GetConfiguredTableAnalysisRule

- **Auth**: `options.Sigv4`
- **Signature**: `GetConfiguredTableAnalysisRule(GetConfiguredTableAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfiguredTableIdentifier`, `AnalysisRuleType`
- **Returns**: `GetConfiguredTableAnalysisRuleOutput`
- **Error**: `ApiException<GetConfiguredTableAnalysisRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetConfiguredTableAnalysisRuleRequest` | `src/AmazonCleanRooms/Requests/AnalysisruleApi/GetConfiguredTableAnalysisRuleRequest.cs` |
| `AnalysisRuleTypeVariantUrhsjb` | `src/AmazonCleanRooms/Models/Enums/AnalysisRuleTypeVariantUrhsjb.cs` |
| `GetConfiguredTableAnalysisRuleOutput` | `src/AmazonCleanRooms/Models/GetConfiguredTableAnalysisRuleOutput.cs` |
| `GetConfiguredTableAnalysisRuleError` | `src/AmazonCleanRooms/Errors/GetConfiguredTableAnalysisRuleError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### GetConfiguredTableAssociationAnalysisRule

- **Auth**: `options.Sigv4`
- **Signature**: `GetConfiguredTableAssociationAnalysisRule(GetConfiguredTableAssociationAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`, `ConfiguredTableAssociationIdentifier`, `AnalysisRuleType`
- **Returns**: `GetConfiguredTableAssociationAnalysisRuleOutput`
- **Error**: `ApiException<GetConfiguredTableAssociationAnalysisRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetConfiguredTableAssociationAnalysisRuleRequest` | `src/AmazonCleanRooms/Requests/AnalysisruleApi/GetConfiguredTableAssociationAnalysisRuleRequest.cs` |
| `AnalysisRuleTypeVariantUrhsjb` | `src/AmazonCleanRooms/Models/Enums/AnalysisRuleTypeVariantUrhsjb.cs` |
| `GetConfiguredTableAssociationAnalysisRuleOutput` | `src/AmazonCleanRooms/Models/GetConfiguredTableAssociationAnalysisRuleOutput.cs` |
| `GetConfiguredTableAssociationAnalysisRuleError` | `src/AmazonCleanRooms/Errors/GetConfiguredTableAssociationAnalysisRuleError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### GetIntermediateTableAnalysisRule

- **Auth**: `options.Sigv4`
- **Signature**: `GetIntermediateTableAnalysisRule(GetIntermediateTableAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`, `IntermediateTableIdentifier`, `AnalysisRuleType`
- **Returns**: `GetIntermediateTableAnalysisRuleOutput`
- **Error**: `ApiException<GetIntermediateTableAnalysisRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIntermediateTableAnalysisRuleRequest` | `src/AmazonCleanRooms/Requests/AnalysisruleApi/GetIntermediateTableAnalysisRuleRequest.cs` |
| `AnalysisRuleTypeWithoutAggregation` | `src/AmazonCleanRooms/Models/Enums/AnalysisRuleTypeWithoutAggregation.cs` |
| `GetIntermediateTableAnalysisRuleOutput` | `src/AmazonCleanRooms/Models/GetIntermediateTableAnalysisRuleOutput.cs` |
| `GetIntermediateTableAnalysisRuleError` | `src/AmazonCleanRooms/Errors/GetIntermediateTableAnalysisRuleError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### GetSchemaAnalysisRule

- **Auth**: `options.Sigv4`
- **Signature**: `GetSchemaAnalysisRule(GetSchemaAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CollaborationIdentifier`, `Name`, `Type`
- **Returns**: `GetSchemaAnalysisRuleOutput`
- **Error**: `ApiException<GetSchemaAnalysisRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSchemaAnalysisRuleRequest` | `src/AmazonCleanRooms/Requests/AnalysisruleApi/GetSchemaAnalysisRuleRequest.cs` |
| `TypeGetSchemaAnalysisRule` | `src/AmazonCleanRooms/Models/Enums/TypeGetSchemaAnalysisRule.cs` |
| `GetSchemaAnalysisRuleOutput` | `src/AmazonCleanRooms/Models/GetSchemaAnalysisRuleOutput.cs` |
| `GetSchemaAnalysisRuleError` | `src/AmazonCleanRooms/Errors/GetSchemaAnalysisRuleError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### UpdateConfiguredTableAnalysisRule

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateConfiguredTableAnalysisRule(UpdateConfiguredTableAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfiguredTableIdentifier`, `AnalysisRuleType`
- **Returns**: `UpdateConfiguredTableAnalysisRuleOutput`
- **Error**: `ApiException<UpdateConfiguredTableAnalysisRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConfiguredTableAnalysisRuleRequest` | `src/AmazonCleanRooms/Requests/AnalysisruleApi/UpdateConfiguredTableAnalysisRuleRequest.cs` |
| `AnalysisRuleTypeVariantUrhsjb` | `src/AmazonCleanRooms/Models/Enums/AnalysisRuleTypeVariantUrhsjb.cs` |
| `ConfiguredTablesAnalysisRuleRequestUpdateConfiguredTableAnalysisRule` | `src/AmazonCleanRooms/Models/ConfiguredTablesAnalysisRuleRequestUpdateConfiguredTableAnalysisRule.cs` |
| `UpdateConfiguredTableAnalysisRuleOutput` | `src/AmazonCleanRooms/Models/UpdateConfiguredTableAnalysisRuleOutput.cs` |
| `UpdateConfiguredTableAnalysisRuleError` | `src/AmazonCleanRooms/Errors/UpdateConfiguredTableAnalysisRuleError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCleanRooms/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### UpdateConfiguredTableAssociationAnalysisRule

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateConfiguredTableAssociationAnalysisRule(UpdateConfiguredTableAssociationAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`, `ConfiguredTableAssociationIdentifier`, `AnalysisRuleType`
- **Returns**: `UpdateConfiguredTableAssociationAnalysisRuleOutput`
- **Error**: `ApiException<UpdateConfiguredTableAssociationAnalysisRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConfiguredTableAssociationAnalysisRuleRequest` | `src/AmazonCleanRooms/Requests/AnalysisruleApi/UpdateConfiguredTableAssociationAnalysisRuleRequest.cs` |
| `AnalysisRuleTypeVariantUrhsjb` | `src/AmazonCleanRooms/Models/Enums/AnalysisRuleTypeVariantUrhsjb.cs` |
| `MembershipsConfiguredTableAssociationsAnalysisRuleAnalysisRuleTypeRequest` | `src/AmazonCleanRooms/Models/MembershipsConfiguredTableAssociationsAnalysisRuleAnalysisRuleTypeRequest.cs` |
| `UpdateConfiguredTableAssociationAnalysisRuleOutput` | `src/AmazonCleanRooms/Models/UpdateConfiguredTableAssociationAnalysisRuleOutput.cs` |
| `UpdateConfiguredTableAssociationAnalysisRuleError` | `src/AmazonCleanRooms/Errors/UpdateConfiguredTableAssociationAnalysisRuleError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### UpdateIntermediateTableAnalysisRule

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateIntermediateTableAnalysisRule(UpdateIntermediateTableAnalysisRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`, `IntermediateTableIdentifier`, `AnalysisRuleType`
- **Returns**: `UpdateIntermediateTableAnalysisRuleOutput`
- **Error**: `ApiException<UpdateIntermediateTableAnalysisRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateIntermediateTableAnalysisRuleRequest` | `src/AmazonCleanRooms/Requests/AnalysisruleApi/UpdateIntermediateTableAnalysisRuleRequest.cs` |
| `AnalysisRuleTypeWithoutAggregation` | `src/AmazonCleanRooms/Models/Enums/AnalysisRuleTypeWithoutAggregation.cs` |
| `MembershipsIntermediateTablesAnalysisRuleAnalysisRuleTypeRequest` | `src/AmazonCleanRooms/Models/MembershipsIntermediateTablesAnalysisRuleAnalysisRuleTypeRequest.cs` |
| `UpdateIntermediateTableAnalysisRuleOutput` | `src/AmazonCleanRooms/Models/UpdateIntermediateTableAnalysisRuleOutput.cs` |
| `UpdateIntermediateTableAnalysisRuleError` | `src/AmazonCleanRooms/Errors/UpdateIntermediateTableAnalysisRuleError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

