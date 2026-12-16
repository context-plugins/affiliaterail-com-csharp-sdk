<!-- Generated file — do not edit; regenerated with the SDK. -->

# Groups — operations

Accessor: `client.Groups` · Source: `src/AffiliaterailCom/Api/Groups.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteV1GroupsById

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteV1GroupsById(DeleteV1GroupsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Deleted`
- **Result**: `Task<ApiResult<Deleted, DeleteV1GroupsByIdError>> DeleteV1GroupsByIdAsResult(DeleteV1GroupsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteV1GroupsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteV1GroupsByIdRequest` | `src/AffiliaterailCom/Requests/Groups/DeleteV1GroupsByIdRequest.cs` |
| `Deleted` | `src/AffiliaterailCom/Models/Deleted.cs` |
| `DeleteV1GroupsByIdError` | `src/AffiliaterailCom/Errors/DeleteV1GroupsByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1Groups

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1Groups(GetV1GroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProgramId`
- **Query params (wire ← C#)**: `program_id` ← `ProgramId`, `limit` ← `Limit`, `starting_after` ← `StartingAfter`, `ending_before` ← `EndingBefore`, `expand[]` ← `Expand`, `include[]` ← `Include`
- **Returns**: `GroupList`
- **Result**: `Task<ApiResult<GroupList, GetV1GroupsError>> GetV1GroupsAsResult(GetV1GroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1GroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1GroupsRequest` | `src/AffiliaterailCom/Requests/Groups/GetV1GroupsRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `GroupList` | `src/AffiliaterailCom/Models/GroupList.cs` |
| `GetV1GroupsError` | `src/AffiliaterailCom/Errors/GetV1GroupsError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1GroupsById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1GroupsById(GetV1GroupsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `expand[]` ← `Expand`, `include[]` ← `Include`
- **Returns**: `Group`
- **Result**: `Task<ApiResult<Group, GetV1GroupsByIdError>> GetV1GroupsByIdAsResult(GetV1GroupsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1GroupsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1GroupsByIdRequest` | `src/AffiliaterailCom/Requests/Groups/GetV1GroupsByIdRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `Group` | `src/AffiliaterailCom/Models/Group.cs` |
| `GetV1GroupsByIdError` | `src/AffiliaterailCom/Errors/GetV1GroupsByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1Groups

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1Groups(PostV1GroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Group`
- **Result**: `Task<ApiResult<Group, PostV1GroupsError>> PostV1GroupsAsResult(PostV1GroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1GroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1GroupsRequest` | `src/AffiliaterailCom/Requests/Groups/PostV1GroupsRequest.cs` |
| `GroupCreate` | `src/AffiliaterailCom/Models/GroupCreate.cs` |
| `Group` | `src/AffiliaterailCom/Models/Group.cs` |
| `PostV1GroupsError` | `src/AffiliaterailCom/Errors/PostV1GroupsError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1GroupsById

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1GroupsById(PostV1GroupsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `Group`
- **Result**: `Task<ApiResult<Group, PostV1GroupsByIdError>> PostV1GroupsByIdAsResult(PostV1GroupsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1GroupsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1GroupsByIdRequest` | `src/AffiliaterailCom/Requests/Groups/PostV1GroupsByIdRequest.cs` |
| `GroupUpdate` | `src/AffiliaterailCom/Models/GroupUpdate.cs` |
| `Group` | `src/AffiliaterailCom/Models/Group.cs` |
| `PostV1GroupsByIdError` | `src/AffiliaterailCom/Errors/PostV1GroupsByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

