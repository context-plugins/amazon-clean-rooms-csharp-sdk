<!-- Generated file — do not edit; regenerated with the SDK. -->

# Memberships — operations

Accessor: `client.Memberships` · Source: `src/AmazonCleanRooms/Api/Memberships.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMembership

- **Auth**: `options.Sigv4`
- **Signature**: `CreateMembership(CreateMembershipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateMembershipOutput`
- **Error**: `ApiException<CreateMembershipError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMembershipRequest` | `src/AmazonCleanRooms/Requests/Memberships/CreateMembershipRequest.cs` |
| `MembershipsRequest` | `src/AmazonCleanRooms/Models/MembershipsRequest.cs` |
| `CreateMembershipOutput` | `src/AmazonCleanRooms/Models/CreateMembershipOutput.cs` |
| `CreateMembershipError` | `src/AmazonCleanRooms/Errors/CreateMembershipError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCleanRooms/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### DeleteMembership

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteMembership(DeleteMembershipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DeleteMembershipError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMembershipRequest` | `src/AmazonCleanRooms/Requests/Memberships/DeleteMembershipRequest.cs` |
| `DeleteMembershipError` | `src/AmazonCleanRooms/Errors/DeleteMembershipError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### GetMembership

- **Auth**: `options.Sigv4`
- **Signature**: `GetMembership(GetMembershipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Returns**: `GetMembershipOutput`
- **Error**: `ApiException<GetMembershipError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMembershipRequest` | `src/AmazonCleanRooms/Requests/Memberships/GetMembershipRequest.cs` |
| `GetMembershipOutput` | `src/AmazonCleanRooms/Models/GetMembershipOutput.cs` |
| `GetMembershipError` | `src/AmazonCleanRooms/Errors/GetMembershipError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### ListMemberships

- **Auth**: `options.Sigv4`
- **Signature**: `ListMemberships(ListMembershipsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `status` ← `Status`
- **Returns**: `ListMembershipsOutput`
- **Error**: `ApiException<ListMembershipsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMembershipsRequest` | `src/AmazonCleanRooms/Requests/Memberships/ListMembershipsRequest.cs` |
| `ListMembershipsOutput` | `src/AmazonCleanRooms/Models/ListMembershipsOutput.cs` |
| `ListMembershipsError` | `src/AmazonCleanRooms/Errors/ListMembershipsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

### UpdateMembership

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateMembership(UpdateMembershipRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MembershipIdentifier`
- **Returns**: `UpdateMembershipOutput`
- **Error**: `ApiException<UpdateMembershipError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMembershipRequest` | `src/AmazonCleanRooms/Requests/Memberships/UpdateMembershipRequest.cs` |
| `MembershipsRequestUpdateMembership` | `src/AmazonCleanRooms/Models/MembershipsRequestUpdateMembership.cs` |
| `UpdateMembershipOutput` | `src/AmazonCleanRooms/Models/UpdateMembershipOutput.cs` |
| `UpdateMembershipError` | `src/AmazonCleanRooms/Errors/UpdateMembershipError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCleanRooms/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCleanRooms/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCleanRooms/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCleanRooms/Models/InternalServerException.cs` |

