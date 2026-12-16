<!-- Generated file — do not edit; regenerated with the SDK. -->

# PayoutBatches — operations

Accessor: `client.PayoutBatches` · Source: `src/AffiliaterailCom/Api/PayoutBatches.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetV1PayoutBatches

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1PayoutBatches(GetV1PayoutBatchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProgramId`
- **Query params (wire ← C#)**: `program_id` ← `ProgramId`, `limit` ← `Limit`, `starting_after` ← `StartingAfter`, `ending_before` ← `EndingBefore`, `expand[]` ← `Expand`, `include[]` ← `Include`
- **Returns**: `PayoutBatchList`
- **Result**: `Task<ApiResult<PayoutBatchList, GetV1PayoutBatchesError>> GetV1PayoutBatchesAsResult(GetV1PayoutBatchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1PayoutBatchesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1PayoutBatchesRequest` | `src/AffiliaterailCom/Requests/PayoutBatches/GetV1PayoutBatchesRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `PayoutBatchList` | `src/AffiliaterailCom/Models/PayoutBatchList.cs` |
| `GetV1PayoutBatchesError` | `src/AffiliaterailCom/Errors/GetV1PayoutBatchesError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1PayoutBatchesById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1PayoutBatchesById(GetV1PayoutBatchesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `PayoutBatch`
- **Result**: `Task<ApiResult<PayoutBatch, GetV1PayoutBatchesByIdError>> GetV1PayoutBatchesByIdAsResult(GetV1PayoutBatchesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1PayoutBatchesByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1PayoutBatchesByIdRequest` | `src/AffiliaterailCom/Requests/PayoutBatches/GetV1PayoutBatchesByIdRequest.cs` |
| `PayoutBatch` | `src/AffiliaterailCom/Models/PayoutBatch.cs` |
| `GetV1PayoutBatchesByIdError` | `src/AffiliaterailCom/Errors/GetV1PayoutBatchesByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1PayoutBatches

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1PayoutBatches(PostV1PayoutBatchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `PayoutBatchRun`
- **Result**: `Task<ApiResult<PayoutBatchRun, PostV1PayoutBatchesError>> PostV1PayoutBatchesAsResult(PostV1PayoutBatchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1PayoutBatchesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1PayoutBatchesRequest` | `src/AffiliaterailCom/Requests/PayoutBatches/PostV1PayoutBatchesRequest.cs` |
| `PayoutBatchCreate` | `src/AffiliaterailCom/Models/PayoutBatchCreate.cs` |
| `PayoutBatchRun` | `src/AffiliaterailCom/Models/PayoutBatchRun.cs` |
| `PostV1PayoutBatchesError` | `src/AffiliaterailCom/Errors/PostV1PayoutBatchesError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

