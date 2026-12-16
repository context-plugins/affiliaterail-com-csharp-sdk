<!-- Generated file — do not edit; regenerated with the SDK. -->

# Coupons — operations

Accessor: `client.Coupons` · Source: `src/AffiliaterailCom/Api/Coupons.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteV1CouponsById

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteV1CouponsById(DeleteV1CouponsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Deleted`
- **Result**: `Task<ApiResult<Deleted, DeleteV1CouponsByIdError>> DeleteV1CouponsByIdAsResult(DeleteV1CouponsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteV1CouponsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteV1CouponsByIdRequest` | `src/AffiliaterailCom/Requests/Coupons/DeleteV1CouponsByIdRequest.cs` |
| `Deleted` | `src/AffiliaterailCom/Models/Deleted.cs` |
| `DeleteV1CouponsByIdError` | `src/AffiliaterailCom/Errors/DeleteV1CouponsByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1Coupons

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1Coupons(GetV1CouponsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProgramId`
- **Query params (wire ← C#)**: `program_id` ← `ProgramId`, `limit` ← `Limit`, `starting_after` ← `StartingAfter`, `ending_before` ← `EndingBefore`, `expand[]` ← `Expand`, `include[]` ← `Include`, `partner_id` ← `PartnerId`
- **Returns**: `CouponList`
- **Result**: `Task<ApiResult<CouponList, GetV1CouponsError>> GetV1CouponsAsResult(GetV1CouponsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1CouponsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1CouponsRequest` | `src/AffiliaterailCom/Requests/Coupons/GetV1CouponsRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `CouponList` | `src/AffiliaterailCom/Models/CouponList.cs` |
| `GetV1CouponsError` | `src/AffiliaterailCom/Errors/GetV1CouponsError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1CouponsById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1CouponsById(GetV1CouponsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `expand[]` ← `Expand`, `include[]` ← `Include`
- **Returns**: `Coupon`
- **Result**: `Task<ApiResult<Coupon, GetV1CouponsByIdError>> GetV1CouponsByIdAsResult(GetV1CouponsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1CouponsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1CouponsByIdRequest` | `src/AffiliaterailCom/Requests/Coupons/GetV1CouponsByIdRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `Coupon` | `src/AffiliaterailCom/Models/Coupon.cs` |
| `GetV1CouponsByIdError` | `src/AffiliaterailCom/Errors/GetV1CouponsByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1Coupons

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1Coupons(PostV1CouponsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Coupon`
- **Result**: `Task<ApiResult<Coupon, PostV1CouponsError>> PostV1CouponsAsResult(PostV1CouponsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1CouponsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1CouponsRequest` | `src/AffiliaterailCom/Requests/Coupons/PostV1CouponsRequest.cs` |
| `CouponCreate` | `src/AffiliaterailCom/Models/CouponCreate.cs` |
| `Coupon` | `src/AffiliaterailCom/Models/Coupon.cs` |
| `PostV1CouponsError` | `src/AffiliaterailCom/Errors/PostV1CouponsError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1CouponsById

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1CouponsById(PostV1CouponsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `Coupon`
- **Result**: `Task<ApiResult<Coupon, PostV1CouponsByIdError>> PostV1CouponsByIdAsResult(PostV1CouponsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1CouponsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1CouponsByIdRequest` | `src/AffiliaterailCom/Requests/Coupons/PostV1CouponsByIdRequest.cs` |
| `CouponUpdate` | `src/AffiliaterailCom/Models/CouponUpdate.cs` |
| `Coupon` | `src/AffiliaterailCom/Models/Coupon.cs` |
| `PostV1CouponsByIdError` | `src/AffiliaterailCom/Errors/PostV1CouponsByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

