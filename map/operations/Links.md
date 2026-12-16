<!-- Generated file — do not edit; regenerated with the SDK. -->

# Links — operations

Accessor: `client.Links` · Source: `src/AffiliaterailCom/Api/Links.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteV1LinksById

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteV1LinksById(DeleteV1LinksByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Deleted`
- **Result**: `Task<ApiResult<Deleted, DeleteV1LinksByIdError>> DeleteV1LinksByIdAsResult(DeleteV1LinksByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteV1LinksByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteV1LinksByIdRequest` | `src/AffiliaterailCom/Requests/Links/DeleteV1LinksByIdRequest.cs` |
| `Deleted` | `src/AffiliaterailCom/Models/Deleted.cs` |
| `DeleteV1LinksByIdError` | `src/AffiliaterailCom/Errors/DeleteV1LinksByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1Links

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1Links(GetV1LinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProgramId`
- **Query params (wire ← C#)**: `program_id` ← `ProgramId`, `limit` ← `Limit`, `starting_after` ← `StartingAfter`, `ending_before` ← `EndingBefore`, `expand[]` ← `Expand`, `include[]` ← `Include`, `partner_id` ← `PartnerId`
- **Returns**: `LinkList`
- **Result**: `Task<ApiResult<LinkList, GetV1LinksError>> GetV1LinksAsResult(GetV1LinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1LinksError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1LinksRequest` | `src/AffiliaterailCom/Requests/Links/GetV1LinksRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `LinkList` | `src/AffiliaterailCom/Models/LinkList.cs` |
| `GetV1LinksError` | `src/AffiliaterailCom/Errors/GetV1LinksError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1LinksById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1LinksById(GetV1LinksByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `expand[]` ← `Expand`, `include[]` ← `Include`
- **Returns**: `Link`
- **Result**: `Task<ApiResult<Link, GetV1LinksByIdError>> GetV1LinksByIdAsResult(GetV1LinksByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1LinksByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1LinksByIdRequest` | `src/AffiliaterailCom/Requests/Links/GetV1LinksByIdRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `Link` | `src/AffiliaterailCom/Models/Link.cs` |
| `GetV1LinksByIdError` | `src/AffiliaterailCom/Errors/GetV1LinksByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1Links

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1Links(PostV1LinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Link`
- **Result**: `Task<ApiResult<Link, PostV1LinksError>> PostV1LinksAsResult(PostV1LinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1LinksError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1LinksRequest` | `src/AffiliaterailCom/Requests/Links/PostV1LinksRequest.cs` |
| `LinkCreate` | `src/AffiliaterailCom/Models/LinkCreate.cs` |
| `Link` | `src/AffiliaterailCom/Models/Link.cs` |
| `PostV1LinksError` | `src/AffiliaterailCom/Errors/PostV1LinksError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1LinksById

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1LinksById(PostV1LinksByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `Link`
- **Result**: `Task<ApiResult<Link, PostV1LinksByIdError>> PostV1LinksByIdAsResult(PostV1LinksByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1LinksByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1LinksByIdRequest` | `src/AffiliaterailCom/Requests/Links/PostV1LinksByIdRequest.cs` |
| `LinkUpdate` | `src/AffiliaterailCom/Models/LinkUpdate.cs` |
| `Link` | `src/AffiliaterailCom/Models/Link.cs` |
| `PostV1LinksByIdError` | `src/AffiliaterailCom/Errors/PostV1LinksByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

