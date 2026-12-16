<!-- Generated file — do not edit; regenerated with the SDK. -->

# Applications — operations

Accessor: `client.Applications` · Source: `src/AffiliaterailCom/Api/Applications.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetV1Applications

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1Applications(GetV1ApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProgramId`
- **Query params (wire ← C#)**: `program_id` ← `ProgramId`, `limit` ← `Limit`, `starting_after` ← `StartingAfter`, `ending_before` ← `EndingBefore`, `expand[]` ← `Expand`, `include[]` ← `Include`, `status` ← `Status`, `partner_id` ← `PartnerId`
- **Returns**: `ApplicationList`
- **Result**: `Task<ApiResult<ApplicationList, GetV1ApplicationsError>> GetV1ApplicationsAsResult(GetV1ApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1ApplicationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1ApplicationsRequest` | `src/AffiliaterailCom/Requests/Applications/GetV1ApplicationsRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `Status` | `src/AffiliaterailCom/Models/Enums/Status.cs` |
| `ApplicationList` | `src/AffiliaterailCom/Models/ApplicationList.cs` |
| `GetV1ApplicationsError` | `src/AffiliaterailCom/Errors/GetV1ApplicationsError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1ApplicationsById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1ApplicationsById(GetV1ApplicationsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `expand[]` ← `Expand`, `include[]` ← `Include`
- **Returns**: `Application`
- **Result**: `Task<ApiResult<Application, GetV1ApplicationsByIdError>> GetV1ApplicationsByIdAsResult(GetV1ApplicationsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1ApplicationsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1ApplicationsByIdRequest` | `src/AffiliaterailCom/Requests/Applications/GetV1ApplicationsByIdRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `Application` | `src/AffiliaterailCom/Models/Application.cs` |
| `GetV1ApplicationsByIdError` | `src/AffiliaterailCom/Errors/GetV1ApplicationsByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1ApplicationsByIdApprove

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1ApplicationsByIdApprove(PostV1ApplicationsByIdApproveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Application`
- **Result**: `Task<ApiResult<Application, PostV1ApplicationsByIdApproveError>> PostV1ApplicationsByIdApproveAsResult(PostV1ApplicationsByIdApproveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1ApplicationsByIdApproveError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1ApplicationsByIdApproveRequest` | `src/AffiliaterailCom/Requests/Applications/PostV1ApplicationsByIdApproveRequest.cs` |
| `Application` | `src/AffiliaterailCom/Models/Application.cs` |
| `PostV1ApplicationsByIdApproveError` | `src/AffiliaterailCom/Errors/PostV1ApplicationsByIdApproveError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1ApplicationsByIdReject

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1ApplicationsByIdReject(PostV1ApplicationsByIdRejectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Application`
- **Result**: `Task<ApiResult<Application, PostV1ApplicationsByIdRejectError>> PostV1ApplicationsByIdRejectAsResult(PostV1ApplicationsByIdRejectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1ApplicationsByIdRejectError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1ApplicationsByIdRejectRequest` | `src/AffiliaterailCom/Requests/Applications/PostV1ApplicationsByIdRejectRequest.cs` |
| `ApplicationReject` | `src/AffiliaterailCom/Models/ApplicationReject.cs` |
| `Application` | `src/AffiliaterailCom/Models/Application.cs` |
| `PostV1ApplicationsByIdRejectError` | `src/AffiliaterailCom/Errors/PostV1ApplicationsByIdRejectError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

