<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AffiliaterailCom/Api/Tags.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteV1TagsById

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteV1TagsById(DeleteV1TagsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Deleted`
- **Result**: `Task<ApiResult<Deleted, DeleteV1TagsByIdError>> DeleteV1TagsByIdAsResult(DeleteV1TagsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteV1TagsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteV1TagsByIdRequest` | `src/AffiliaterailCom/Requests/Tags/DeleteV1TagsByIdRequest.cs` |
| `Deleted` | `src/AffiliaterailCom/Models/Deleted.cs` |
| `DeleteV1TagsByIdError` | `src/AffiliaterailCom/Errors/DeleteV1TagsByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1Tags

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1Tags(GetV1TagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProgramId`
- **Query params (wire ← C#)**: `program_id` ← `ProgramId`, `limit` ← `Limit`, `starting_after` ← `StartingAfter`, `ending_before` ← `EndingBefore`, `expand[]` ← `Expand`, `include[]` ← `Include`
- **Returns**: `TagList`
- **Result**: `Task<ApiResult<TagList, GetV1TagsError>> GetV1TagsAsResult(GetV1TagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1TagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1TagsRequest` | `src/AffiliaterailCom/Requests/Tags/GetV1TagsRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `TagList` | `src/AffiliaterailCom/Models/TagList.cs` |
| `GetV1TagsError` | `src/AffiliaterailCom/Errors/GetV1TagsError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1TagsById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1TagsById(GetV1TagsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Tag`
- **Result**: `Task<ApiResult<Tag, GetV1TagsByIdError>> GetV1TagsByIdAsResult(GetV1TagsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1TagsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1TagsByIdRequest` | `src/AffiliaterailCom/Requests/Tags/GetV1TagsByIdRequest.cs` |
| `Tag` | `src/AffiliaterailCom/Models/Tag.cs` |
| `GetV1TagsByIdError` | `src/AffiliaterailCom/Errors/GetV1TagsByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1Tags

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1Tags(PostV1TagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Tag`
- **Result**: `Task<ApiResult<Tag, PostV1TagsError>> PostV1TagsAsResult(PostV1TagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1TagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1TagsRequest` | `src/AffiliaterailCom/Requests/Tags/PostV1TagsRequest.cs` |
| `TagCreate` | `src/AffiliaterailCom/Models/TagCreate.cs` |
| `Tag` | `src/AffiliaterailCom/Models/Tag.cs` |
| `PostV1TagsError` | `src/AffiliaterailCom/Errors/PostV1TagsError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1TagsById

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1TagsById(PostV1TagsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `Tag`
- **Result**: `Task<ApiResult<Tag, PostV1TagsByIdError>> PostV1TagsByIdAsResult(PostV1TagsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1TagsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1TagsByIdRequest` | `src/AffiliaterailCom/Requests/Tags/PostV1TagsByIdRequest.cs` |
| `TagUpdate` | `src/AffiliaterailCom/Models/TagUpdate.cs` |
| `Tag` | `src/AffiliaterailCom/Models/Tag.cs` |
| `PostV1TagsByIdError` | `src/AffiliaterailCom/Errors/PostV1TagsByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

