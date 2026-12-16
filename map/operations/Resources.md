<!-- Generated file — do not edit; regenerated with the SDK. -->

# Resources — operations

Accessor: `client.Resources` · Source: `src/AffiliaterailCom/Api/Resources.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteV1ResourcesById

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteV1ResourcesById(DeleteV1ResourcesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Deleted`
- **Result**: `Task<ApiResult<Deleted, DeleteV1ResourcesByIdError>> DeleteV1ResourcesByIdAsResult(DeleteV1ResourcesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteV1ResourcesByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteV1ResourcesByIdRequest` | `src/AffiliaterailCom/Requests/Resources/DeleteV1ResourcesByIdRequest.cs` |
| `Deleted` | `src/AffiliaterailCom/Models/Deleted.cs` |
| `DeleteV1ResourcesByIdError` | `src/AffiliaterailCom/Errors/DeleteV1ResourcesByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1Resources

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1Resources(GetV1ResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProgramId`
- **Query params (wire ← C#)**: `program_id` ← `ProgramId`, `limit` ← `Limit`, `starting_after` ← `StartingAfter`, `ending_before` ← `EndingBefore`, `expand[]` ← `Expand`, `include[]` ← `Include`
- **Returns**: `ResourceList`
- **Result**: `Task<ApiResult<ResourceList, GetV1ResourcesError>> GetV1ResourcesAsResult(GetV1ResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1ResourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1ResourcesRequest` | `src/AffiliaterailCom/Requests/Resources/GetV1ResourcesRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `ResourceList` | `src/AffiliaterailCom/Models/ResourceList.cs` |
| `GetV1ResourcesError` | `src/AffiliaterailCom/Errors/GetV1ResourcesError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1ResourcesById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1ResourcesById(GetV1ResourcesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Resource`
- **Result**: `Task<ApiResult<Resource, GetV1ResourcesByIdError>> GetV1ResourcesByIdAsResult(GetV1ResourcesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1ResourcesByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1ResourcesByIdRequest` | `src/AffiliaterailCom/Requests/Resources/GetV1ResourcesByIdRequest.cs` |
| `Resource` | `src/AffiliaterailCom/Models/Resource.cs` |
| `GetV1ResourcesByIdError` | `src/AffiliaterailCom/Errors/GetV1ResourcesByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1Resources

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1Resources(PostV1ResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Resource`
- **Result**: `Task<ApiResult<Resource, PostV1ResourcesError>> PostV1ResourcesAsResult(PostV1ResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1ResourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1ResourcesRequest` | `src/AffiliaterailCom/Requests/Resources/PostV1ResourcesRequest.cs` |
| `ResourceCreate` | `src/AffiliaterailCom/Models/ResourceCreate.cs` |
| `Resource` | `src/AffiliaterailCom/Models/Resource.cs` |
| `PostV1ResourcesError` | `src/AffiliaterailCom/Errors/PostV1ResourcesError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1ResourcesById

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1ResourcesById(PostV1ResourcesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `Resource`
- **Result**: `Task<ApiResult<Resource, PostV1ResourcesByIdError>> PostV1ResourcesByIdAsResult(PostV1ResourcesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1ResourcesByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1ResourcesByIdRequest` | `src/AffiliaterailCom/Requests/Resources/PostV1ResourcesByIdRequest.cs` |
| `ResourceUpdate` | `src/AffiliaterailCom/Models/ResourceUpdate.cs` |
| `Resource` | `src/AffiliaterailCom/Models/Resource.cs` |
| `PostV1ResourcesByIdError` | `src/AffiliaterailCom/Errors/PostV1ResourcesByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

