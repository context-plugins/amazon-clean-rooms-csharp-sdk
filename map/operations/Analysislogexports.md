<!-- Generated file — do not edit; regenerated with the SDK. -->

# Analysislogexports — operations

Accessor: `client.Analysislogexports` · Source: `src/AmazonCleanRooms/Api/Analysislogexports.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetAnalysisLogExport

- **Auth**: `options.Sigv4`
- **Signature**: `GetAnalysisLogExport(GetAnalysisLogExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`, `AnalysisLogExportIdentifier`
- **Returns**: `GetAnalysisLogExportOutput`
- **Error**: `ApiException<GetAnalysisLogExportError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAnalysisLogExportRequest` | `src/AmazonCleanRooms/Requests/Analysislogexports/GetAnalysisLogExportRequest.cs` |
| `GetAnalysisLogExportOutput` | `src/AmazonCleanRooms/Models/GetAnalysisLogExportOutput.cs` |
| `GetAnalysisLogExportError` | `src/AmazonCleanRooms/Errors/GetAnalysisLogExportError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### ListAnalysisLogExports

- **Auth**: `options.Sigv4`
- **Signature**: `ListAnalysisLogExports(ListAnalysisLogExportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Query params (wire ← C#)**: `analysisIdentifier` ← `AnalysisIdentifier`, `status` ← `Status`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListAnalysisLogExportsOutput`
- **Error**: `ApiException<ListAnalysisLogExportsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAnalysisLogExportsRequest` | `src/AmazonCleanRooms/Requests/Analysislogexports/ListAnalysisLogExportsRequest.cs` |
| `StatusListAnalysisLogExports` | `src/AmazonCleanRooms/Models/Enums/StatusListAnalysisLogExports.cs` |
| `ListAnalysisLogExportsOutput` | `src/AmazonCleanRooms/Models/ListAnalysisLogExportsOutput.cs` |
| `ListAnalysisLogExportsError` | `src/AmazonCleanRooms/Errors/ListAnalysisLogExportsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### StartAnalysisLogExport

- **Auth**: `options.Sigv4`
- **Signature**: `StartAnalysisLogExport(StartAnalysisLogExportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Returns**: `StartAnalysisLogExportOutput`
- **Error**: `ApiException<StartAnalysisLogExportError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartAnalysisLogExportRequest` | `src/AmazonCleanRooms/Requests/Analysislogexports/StartAnalysisLogExportRequest.cs` |
| `MembershipsAnalysislogexportsRequest` | `src/AmazonCleanRooms/Models/MembershipsAnalysislogexportsRequest.cs` |
| `StartAnalysisLogExportOutput` | `src/AmazonCleanRooms/Models/StartAnalysisLogExportOutput.cs` |
| `StartAnalysisLogExportError` | `src/AmazonCleanRooms/Errors/StartAnalysisLogExportError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCleanRooms/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

