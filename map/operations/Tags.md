<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AmazonCleanRooms/Api/Tags.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `ListTagsForResourceOutput`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonCleanRooms/Requests/Tags/ListTagsForResourceRequest.cs` |
| `ListTagsForResourceOutput` | `src/AmazonCleanRooms/Models/ListTagsForResourceOutput.cs` |
| `ListTagsForResourceError` | `src/AmazonCleanRooms/Errors/ListTagsForResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonCleanRooms/Requests/Tags/TagResourceRequest.cs` |
| `ListTagsForResourceOutput` | `src/AmazonCleanRooms/Models/ListTagsForResourceOutput.cs` |
| `TagResourceError` | `src/AmazonCleanRooms/Errors/TagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonCleanRooms/Requests/Tags/UntagResourceRequest.cs` |
| `UntagResourceError` | `src/AmazonCleanRooms/Errors/UntagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonCleanRooms/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonCleanRooms/Models/ResourceNotFoundException.cs` |

