<!-- Generated file — do not edit; regenerated with the SDK. -->

# Risk — operations

Accessor: `client.Risk` · Source: `src/AffiliaterailCom/Api/Risk.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetV1RiskFlags

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1RiskFlags(GetV1RiskFlagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProgramId`
- **Query params (wire ← C#)**: `program_id` ← `ProgramId`, `status` ← `Status`, `partner_id` ← `PartnerId`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `RiskFlagList`
- **Result**: `Task<ApiResult<RiskFlagList, GetV1RiskFlagsError>> GetV1RiskFlagsAsResult(GetV1RiskFlagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1RiskFlagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1RiskFlagsRequest` | `src/AffiliaterailCom/Requests/Risk/GetV1RiskFlagsRequest.cs` |
| `StatusOpen` | `src/AffiliaterailCom/Models/Enums/StatusOpen.cs` |
| `RiskFlagList` | `src/AffiliaterailCom/Models/RiskFlagList.cs` |
| `GetV1RiskFlagsError` | `src/AffiliaterailCom/Errors/GetV1RiskFlagsError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1RiskFlagsById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1RiskFlagsById(GetV1RiskFlagsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `RiskFlag`
- **Result**: `Task<ApiResult<RiskFlag, GetV1RiskFlagsByIdError>> GetV1RiskFlagsByIdAsResult(GetV1RiskFlagsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1RiskFlagsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1RiskFlagsByIdRequest` | `src/AffiliaterailCom/Requests/Risk/GetV1RiskFlagsByIdRequest.cs` |
| `RiskFlag` | `src/AffiliaterailCom/Models/RiskFlag.cs` |
| `GetV1RiskFlagsByIdError` | `src/AffiliaterailCom/Errors/GetV1RiskFlagsByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1RiskFlagsByIdResolve

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1RiskFlagsByIdResolve(PostV1RiskFlagsByIdResolveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `RiskFlag`
- **Result**: `Task<ApiResult<RiskFlag, PostV1RiskFlagsByIdResolveError>> PostV1RiskFlagsByIdResolveAsResult(PostV1RiskFlagsByIdResolveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1RiskFlagsByIdResolveError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1RiskFlagsByIdResolveRequest` | `src/AffiliaterailCom/Requests/Risk/PostV1RiskFlagsByIdResolveRequest.cs` |
| `RiskFlagResolve` | `src/AffiliaterailCom/Models/RiskFlagResolve.cs` |
| `RiskFlag` | `src/AffiliaterailCom/Models/RiskFlag.cs` |
| `PostV1RiskFlagsByIdResolveError` | `src/AffiliaterailCom/Errors/PostV1RiskFlagsByIdResolveError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

