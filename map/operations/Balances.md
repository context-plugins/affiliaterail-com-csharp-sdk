<!-- Generated file — do not edit; regenerated with the SDK. -->

# Balances — operations

Accessor: `client.Balances` · Source: `src/AffiliaterailCom/Api/Balances.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetV1Balances

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1Balances(GetV1BalancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProgramId`
- **Query params (wire ← C#)**: `program_id` ← `ProgramId`, `limit` ← `Limit`, `starting_after` ← `StartingAfter`, `ending_before` ← `EndingBefore`, `expand[]` ← `Expand`, `include[]` ← `Include`, `partner_id` ← `PartnerId`, `currency` ← `Currency`
- **Returns**: `BalanceList`
- **Result**: `Task<ApiResult<BalanceList, GetV1BalancesError>> GetV1BalancesAsResult(GetV1BalancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1BalancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1BalancesRequest` | `src/AffiliaterailCom/Requests/Balances/GetV1BalancesRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `BalanceList` | `src/AffiliaterailCom/Models/BalanceList.cs` |
| `GetV1BalancesError` | `src/AffiliaterailCom/Errors/GetV1BalancesError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1BalancesById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1BalancesById(GetV1BalancesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `expand[]` ← `Expand`, `include[]` ← `Include`
- **Returns**: `Balance`
- **Result**: `Task<ApiResult<Balance, GetV1BalancesByIdError>> GetV1BalancesByIdAsResult(GetV1BalancesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1BalancesByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1BalancesByIdRequest` | `src/AffiliaterailCom/Requests/Balances/GetV1BalancesByIdRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `Balance` | `src/AffiliaterailCom/Models/Balance.cs` |
| `GetV1BalancesByIdError` | `src/AffiliaterailCom/Errors/GetV1BalancesByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

