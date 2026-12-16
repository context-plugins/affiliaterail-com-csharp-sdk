<!-- Generated file — do not edit; regenerated with the SDK. -->

# Commissions — operations

Accessor: `client.Commissions` · Source: `src/AffiliaterailCom/Api/Commissions.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetV1Commissions

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1Commissions(GetV1CommissionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProgramId`
- **Query params (wire ← C#)**: `program_id` ← `ProgramId`, `limit` ← `Limit`, `starting_after` ← `StartingAfter`, `ending_before` ← `EndingBefore`, `expand[]` ← `Expand`, `include[]` ← `Include`, `partner_id` ← `PartnerId`, `status` ← `Status`, `sale_id` ← `SaleId`, `payout_id` ← `PayoutId`, `kind` ← `Kind`
- **Returns**: `CommissionList`
- **Result**: `Task<ApiResult<CommissionList, GetV1CommissionsError>> GetV1CommissionsAsResult(GetV1CommissionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1CommissionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1CommissionsRequest` | `src/AffiliaterailCom/Requests/Commissions/GetV1CommissionsRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `StatusAffiliaterailComCommissionsApi` | `src/AffiliaterailCom/Models/Enums/StatusAffiliaterailComCommissionsApi.cs` |
| `Kind` | `src/AffiliaterailCom/Models/Enums/Kind.cs` |
| `CommissionList` | `src/AffiliaterailCom/Models/CommissionList.cs` |
| `GetV1CommissionsError` | `src/AffiliaterailCom/Errors/GetV1CommissionsError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1CommissionsById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1CommissionsById(GetV1CommissionsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `expand[]` ← `Expand`, `include[]` ← `Include`
- **Returns**: `Commission`
- **Result**: `Task<ApiResult<Commission, GetV1CommissionsByIdError>> GetV1CommissionsByIdAsResult(GetV1CommissionsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1CommissionsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1CommissionsByIdRequest` | `src/AffiliaterailCom/Requests/Commissions/GetV1CommissionsByIdRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `Commission` | `src/AffiliaterailCom/Models/Commission.cs` |
| `GetV1CommissionsByIdError` | `src/AffiliaterailCom/Errors/GetV1CommissionsByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1CommissionsMaturing

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1CommissionsMaturing(GetV1CommissionsMaturingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProgramId`, `From`, `To`
- **Query params (wire ← C#)**: `program_id` ← `ProgramId`, `from` ← `From`, `to` ← `To`, `limit` ← `Limit`, `starting_after` ← `StartingAfter`, `ending_before` ← `EndingBefore`, `expand[]` ← `Expand`, `include[]` ← `Include`, `partner_id` ← `PartnerId`, `status` ← `Status`
- **Returns**: `MaturingCommissionList`
- **Result**: `Task<ApiResult<MaturingCommissionList, GetV1CommissionsMaturingError>> GetV1CommissionsMaturingAsResult(GetV1CommissionsMaturingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1CommissionsMaturingError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1CommissionsMaturingRequest` | `src/AffiliaterailCom/Requests/Commissions/GetV1CommissionsMaturingRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `StatusGetV1CommissionsMaturing` | `src/AffiliaterailCom/Models/Enums/StatusGetV1CommissionsMaturing.cs` |
| `MaturingCommissionList` | `src/AffiliaterailCom/Models/MaturingCommissionList.cs` |
| `GetV1CommissionsMaturingError` | `src/AffiliaterailCom/Errors/GetV1CommissionsMaturingError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1Commissions

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1Commissions(PostV1CommissionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Commission`
- **Result**: `Task<ApiResult<Commission, PostV1CommissionsError>> PostV1CommissionsAsResult(PostV1CommissionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1CommissionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1CommissionsRequest` | `src/AffiliaterailCom/Requests/Commissions/PostV1CommissionsRequest.cs` |
| `CommissionCreate` | `src/AffiliaterailCom/Models/CommissionCreate.cs` |
| `Commission` | `src/AffiliaterailCom/Models/Commission.cs` |
| `PostV1CommissionsError` | `src/AffiliaterailCom/Errors/PostV1CommissionsError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1CommissionsByIdApprove

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1CommissionsByIdApprove(PostV1CommissionsByIdApproveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Commission`
- **Result**: `Task<ApiResult<Commission, PostV1CommissionsByIdApproveError>> PostV1CommissionsByIdApproveAsResult(PostV1CommissionsByIdApproveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1CommissionsByIdApproveError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1CommissionsByIdApproveRequest` | `src/AffiliaterailCom/Requests/Commissions/PostV1CommissionsByIdApproveRequest.cs` |
| `CommissionDecision` | `src/AffiliaterailCom/Models/CommissionDecision.cs` |
| `Commission` | `src/AffiliaterailCom/Models/Commission.cs` |
| `PostV1CommissionsByIdApproveError` | `src/AffiliaterailCom/Errors/PostV1CommissionsByIdApproveError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1CommissionsByIdReject

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1CommissionsByIdReject(PostV1CommissionsByIdRejectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `Commission`
- **Result**: `Task<ApiResult<Commission, PostV1CommissionsByIdRejectError>> PostV1CommissionsByIdRejectAsResult(PostV1CommissionsByIdRejectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1CommissionsByIdRejectError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1CommissionsByIdRejectRequest` | `src/AffiliaterailCom/Requests/Commissions/PostV1CommissionsByIdRejectRequest.cs` |
| `CommissionReject` | `src/AffiliaterailCom/Models/CommissionReject.cs` |
| `Commission` | `src/AffiliaterailCom/Models/Commission.cs` |
| `PostV1CommissionsByIdRejectError` | `src/AffiliaterailCom/Errors/PostV1CommissionsByIdRejectError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

