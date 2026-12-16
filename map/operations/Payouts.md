<!-- Generated file — do not edit; regenerated with the SDK. -->

# Payouts — operations

Accessor: `client.Payouts` · Source: `src/AffiliaterailCom/Api/Payouts.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetV1Payouts

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1Payouts(GetV1PayoutsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProgramId`
- **Query params (wire ← C#)**: `program_id` ← `ProgramId`, `limit` ← `Limit`, `starting_after` ← `StartingAfter`, `ending_before` ← `EndingBefore`, `expand[]` ← `Expand`, `include[]` ← `Include`, `partner_id` ← `PartnerId`, `batch_id` ← `BatchId`, `status` ← `Status`
- **Returns**: `PayoutList`
- **Result**: `Task<ApiResult<PayoutList, GetV1PayoutsError>> GetV1PayoutsAsResult(GetV1PayoutsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1PayoutsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1PayoutsRequest` | `src/AffiliaterailCom/Requests/Payouts/GetV1PayoutsRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `StatusAffiliaterailComPayoutsApi` | `src/AffiliaterailCom/Models/Enums/StatusAffiliaterailComPayoutsApi.cs` |
| `PayoutList` | `src/AffiliaterailCom/Models/PayoutList.cs` |
| `GetV1PayoutsError` | `src/AffiliaterailCom/Errors/GetV1PayoutsError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1PayoutsById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1PayoutsById(GetV1PayoutsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `expand[]` ← `Expand`, `include[]` ← `Include`
- **Returns**: `Payout`
- **Result**: `Task<ApiResult<Payout, GetV1PayoutsByIdError>> GetV1PayoutsByIdAsResult(GetV1PayoutsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1PayoutsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1PayoutsByIdRequest` | `src/AffiliaterailCom/Requests/Payouts/GetV1PayoutsByIdRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `Payout` | `src/AffiliaterailCom/Models/Payout.cs` |
| `GetV1PayoutsByIdError` | `src/AffiliaterailCom/Errors/GetV1PayoutsByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1PayoutsByIdMarkPaid

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1PayoutsByIdMarkPaid(PostV1PayoutsByIdMarkPaidRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Payout`
- **Result**: `Task<ApiResult<Payout, PostV1PayoutsByIdMarkPaidError>> PostV1PayoutsByIdMarkPaidAsResult(PostV1PayoutsByIdMarkPaidRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1PayoutsByIdMarkPaidError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1PayoutsByIdMarkPaidRequest` | `src/AffiliaterailCom/Requests/Payouts/PostV1PayoutsByIdMarkPaidRequest.cs` |
| `PayoutMarkPaid` | `src/AffiliaterailCom/Models/PayoutMarkPaid.cs` |
| `Payout` | `src/AffiliaterailCom/Models/Payout.cs` |
| `PostV1PayoutsByIdMarkPaidError` | `src/AffiliaterailCom/Errors/PostV1PayoutsByIdMarkPaidError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

