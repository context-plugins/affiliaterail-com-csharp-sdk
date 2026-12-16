<!-- Generated file — do not edit; regenerated with the SDK. -->

# Programs — operations

Accessor: `client.Programs` · Source: `src/AffiliaterailCom/Api/Programs.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetV1Programs

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1Programs(GetV1ProgramsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `starting_after` ← `StartingAfter`, `ending_before` ← `EndingBefore`, `include[]` ← `Include`
- **Returns**: `ProgramList`
- **Result**: `Task<ApiResult<ProgramList, GetV1ProgramsError>> GetV1ProgramsAsResult(GetV1ProgramsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1ProgramsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1ProgramsRequest` | `src/AffiliaterailCom/Requests/Programs/GetV1ProgramsRequest.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `ProgramList` | `src/AffiliaterailCom/Models/ProgramList.cs` |
| `GetV1ProgramsError` | `src/AffiliaterailCom/Errors/GetV1ProgramsError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1ProgramsById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1ProgramsById(GetV1ProgramsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `expand[]` ← `Expand`, `include[]` ← `Include`
- **Returns**: `Program`
- **Result**: `Task<ApiResult<Program, GetV1ProgramsByIdError>> GetV1ProgramsByIdAsResult(GetV1ProgramsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1ProgramsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1ProgramsByIdRequest` | `src/AffiliaterailCom/Requests/Programs/GetV1ProgramsByIdRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `IncludeGetV1ProgramsById` | `src/AffiliaterailCom/Models/AnyOf/IncludeGetV1ProgramsById.cs` |
| `Program` | `src/AffiliaterailCom/Models/Program.cs` |
| `GetV1ProgramsByIdError` | `src/AffiliaterailCom/Errors/GetV1ProgramsByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1ProgramsById

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1ProgramsById(PostV1ProgramsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `Program`
- **Result**: `Task<ApiResult<Program, PostV1ProgramsByIdError>> PostV1ProgramsByIdAsResult(PostV1ProgramsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1ProgramsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1ProgramsByIdRequest` | `src/AffiliaterailCom/Requests/Programs/PostV1ProgramsByIdRequest.cs` |
| `ProgramUpdate` | `src/AffiliaterailCom/Models/ProgramUpdate.cs` |
| `Program` | `src/AffiliaterailCom/Models/Program.cs` |
| `PostV1ProgramsByIdError` | `src/AffiliaterailCom/Errors/PostV1ProgramsByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

