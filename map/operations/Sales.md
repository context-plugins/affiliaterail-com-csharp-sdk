<!-- Generated file — do not edit; regenerated with the SDK. -->

# Sales — operations

Accessor: `client.Sales` · Source: `src/AffiliaterailCom/Api/Sales.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetV1Sales

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1Sales(GetV1SalesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProgramId`
- **Query params (wire ← C#)**: `program_id` ← `ProgramId`, `limit` ← `Limit`, `starting_after` ← `StartingAfter`, `ending_before` ← `EndingBefore`, `expand[]` ← `Expand`, `include[]` ← `Include`, `partner_id` ← `PartnerId`, `customer_id` ← `CustomerId`, `occurred_after` ← `OccurredAfter`, `occurred_before` ← `OccurredBefore`, `refunded` ← `Refunded`
- **Returns**: `SaleList`
- **Result**: `Task<ApiResult<SaleList, GetV1SalesError>> GetV1SalesAsResult(GetV1SalesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1SalesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1SalesRequest` | `src/AffiliaterailCom/Requests/Sales/GetV1SalesRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `Refunded` | `src/AffiliaterailCom/Models/Enums/Refunded.cs` |
| `SaleList` | `src/AffiliaterailCom/Models/SaleList.cs` |
| `GetV1SalesError` | `src/AffiliaterailCom/Errors/GetV1SalesError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1SalesById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1SalesById(GetV1SalesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `expand[]` ← `Expand`, `include[]` ← `Include`
- **Returns**: `Sale`
- **Result**: `Task<ApiResult<Sale, GetV1SalesByIdError>> GetV1SalesByIdAsResult(GetV1SalesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1SalesByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1SalesByIdRequest` | `src/AffiliaterailCom/Requests/Sales/GetV1SalesByIdRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `Sale` | `src/AffiliaterailCom/Models/Sale.cs` |
| `GetV1SalesByIdError` | `src/AffiliaterailCom/Errors/GetV1SalesByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1Sales

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1Sales(PostV1SalesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `SaleWithOutcome`
- **Result**: `Task<ApiResult<SaleWithOutcome, PostV1SalesError>> PostV1SalesAsResult(PostV1SalesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1SalesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 409, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1SalesRequest` | `src/AffiliaterailCom/Requests/Sales/PostV1SalesRequest.cs` |
| `SaleCreate` | `src/AffiliaterailCom/Models/SaleCreate.cs` |
| `SaleWithOutcome` | `src/AffiliaterailCom/Models/SaleWithOutcome.cs` |
| `PostV1SalesError` | `src/AffiliaterailCom/Errors/PostV1SalesError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1SalesByIdRefund

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1SalesByIdRefund(PostV1SalesByIdRefundRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `RefundResult`
- **Result**: `Task<ApiResult<RefundResult, PostV1SalesByIdRefundError>> PostV1SalesByIdRefundAsResult(PostV1SalesByIdRefundRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1SalesByIdRefundError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1SalesByIdRefundRequest` | `src/AffiliaterailCom/Requests/Sales/PostV1SalesByIdRefundRequest.cs` |
| `V1SalesRefundRequest` | `src/AffiliaterailCom/Models/V1SalesRefundRequest.cs` |
| `RefundResult` | `src/AffiliaterailCom/Models/RefundResult.cs` |
| `PostV1SalesByIdRefundError` | `src/AffiliaterailCom/Errors/PostV1SalesByIdRefundError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

