<!-- Generated file — do not edit; regenerated with the SDK. -->

# Protectedjobs — operations

Accessor: `client.Protectedjobs` · Source: `src/AmazonCleanRooms/Api/Protectedjobs.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetProtectedJob

- **Auth**: `options.Sigv4`
- **Signature**: `GetProtectedJob(GetProtectedJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`, `ProtectedJobIdentifier`
- **Returns**: `GetProtectedJobOutput`
- **Error**: `ApiException<GetProtectedJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetProtectedJobRequest` | `src/AmazonCleanRooms/Requests/Protectedjobs/GetProtectedJobRequest.cs` |
| `GetProtectedJobOutput` | `src/AmazonCleanRooms/Models/GetProtectedJobOutput.cs` |
| `GetProtectedJobError` | `src/AmazonCleanRooms/Errors/GetProtectedJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### ListProtectedJobs

- **Auth**: `options.Sigv4`
- **Signature**: `ListProtectedJobs(ListProtectedJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Query params (wire ← C#)**: `status` ← `Status`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListProtectedJobsOutput`
- **Error**: `ApiException<ListProtectedJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProtectedJobsRequest` | `src/AmazonCleanRooms/Requests/Protectedjobs/ListProtectedJobsRequest.cs` |
| `StatusListProtectedJobs` | `src/AmazonCleanRooms/Models/Enums/StatusListProtectedJobs.cs` |
| `ListProtectedJobsOutput` | `src/AmazonCleanRooms/Models/ListProtectedJobsOutput.cs` |
| `ListProtectedJobsError` | `src/AmazonCleanRooms/Errors/ListProtectedJobsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### StartProtectedJob

- **Auth**: `options.Sigv4`
- **Signature**: `StartProtectedJob(StartProtectedJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Returns**: `StartProtectedJobOutput`
- **Error**: `ApiException<StartProtectedJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartProtectedJobRequest` | `src/AmazonCleanRooms/Requests/Protectedjobs/StartProtectedJobRequest.cs` |
| `MembershipsProtectedJobsRequestStartProtectedJob` | `src/AmazonCleanRooms/Models/MembershipsProtectedJobsRequestStartProtectedJob.cs` |
| `StartProtectedJobOutput` | `src/AmazonCleanRooms/Models/StartProtectedJobOutput.cs` |
| `StartProtectedJobError` | `src/AmazonCleanRooms/Errors/StartProtectedJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCleanRooms/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### UpdateProtectedJob

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateProtectedJob(UpdateProtectedJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`, `ProtectedJobIdentifier`
- **Returns**: `UpdateProtectedJobOutput`
- **Error**: `ApiException<UpdateProtectedJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateProtectedJobRequest` | `src/AmazonCleanRooms/Requests/Protectedjobs/UpdateProtectedJobRequest.cs` |
| `MembershipsProtectedJobsRequest` | `src/AmazonCleanRooms/Models/MembershipsProtectedJobsRequest.cs` |
| `UpdateProtectedJobOutput` | `src/AmazonCleanRooms/Models/UpdateProtectedJobOutput.cs` |
| `UpdateProtectedJobError` | `src/AmazonCleanRooms/Errors/UpdateProtectedJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

