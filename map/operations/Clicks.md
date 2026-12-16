<!-- Generated file — do not edit; regenerated with the SDK. -->

# Clicks — operations

Accessor: `client.Clicks` · Source: `src/AffiliaterailCom/Api/Clicks.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetV1Clicks

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1Clicks(GetV1ClicksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProgramId`
- **Query params (wire ← C#)**: `program_id` ← `ProgramId`, `limit` ← `Limit`, `starting_after` ← `StartingAfter`, `ending_before` ← `EndingBefore`, `expand[]` ← `Expand`, `include[]` ← `Include`, `partner_id` ← `PartnerId`, `link_id` ← `LinkId`, `referral_id` ← `ReferralId`
- **Returns**: `ClickList`
- **Result**: `Task<ApiResult<ClickList, GetV1ClicksError>> GetV1ClicksAsResult(GetV1ClicksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1ClicksError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1ClicksRequest` | `src/AffiliaterailCom/Requests/Clicks/GetV1ClicksRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `ClickList` | `src/AffiliaterailCom/Models/ClickList.cs` |
| `GetV1ClicksError` | `src/AffiliaterailCom/Errors/GetV1ClicksError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1ClicksById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1ClicksById(GetV1ClicksByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `expand[]` ← `Expand`, `include[]` ← `Include`
- **Returns**: `Click`
- **Result**: `Task<ApiResult<Click, GetV1ClicksByIdError>> GetV1ClicksByIdAsResult(GetV1ClicksByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1ClicksByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1ClicksByIdRequest` | `src/AffiliaterailCom/Requests/Clicks/GetV1ClicksByIdRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `Click` | `src/AffiliaterailCom/Models/Click.cs` |
| `GetV1ClicksByIdError` | `src/AffiliaterailCom/Errors/GetV1ClicksByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1Clicks

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1Clicks(PostV1ClicksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Click`
- **Result**: `Task<ApiResult<Click, PostV1ClicksError>> PostV1ClicksAsResult(PostV1ClicksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1ClicksError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1ClicksRequest` | `src/AffiliaterailCom/Requests/Clicks/PostV1ClicksRequest.cs` |
| `ClickCreate` | `src/AffiliaterailCom/Models/ClickCreate.cs` |
| `Click` | `src/AffiliaterailCom/Models/Click.cs` |
| `PostV1ClicksError` | `src/AffiliaterailCom/Errors/PostV1ClicksError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

