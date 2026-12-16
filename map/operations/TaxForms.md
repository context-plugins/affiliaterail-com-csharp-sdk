<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaxForms — operations

Accessor: `client.TaxForms` · Source: `src/AffiliaterailCom/Api/TaxForms.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetV1TaxFormStatuses

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1TaxFormStatuses(GetV1TaxFormStatusesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProgramId`
- **Query params (wire ← C#)**: `program_id` ← `ProgramId`, `limit` ← `Limit`, `starting_after` ← `StartingAfter`, `ending_before` ← `EndingBefore`, `expand[]` ← `Expand`, `include[]` ← `Include`, `partner_id` ← `PartnerId`, `status` ← `Status`
- **Returns**: `TaxFormStatusList`
- **Result**: `Task<ApiResult<TaxFormStatusList, GetV1TaxFormStatusesError>> GetV1TaxFormStatusesAsResult(GetV1TaxFormStatusesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1TaxFormStatusesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1TaxFormStatusesRequest` | `src/AffiliaterailCom/Requests/TaxForms/GetV1TaxFormStatusesRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `StatusAffiliaterailComTaxFormsApi` | `src/AffiliaterailCom/Models/Enums/StatusAffiliaterailComTaxFormsApi.cs` |
| `TaxFormStatusList` | `src/AffiliaterailCom/Models/TaxFormStatusList.cs` |
| `GetV1TaxFormStatusesError` | `src/AffiliaterailCom/Errors/GetV1TaxFormStatusesError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1TaxFormStatusesById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1TaxFormStatusesById(GetV1TaxFormStatusesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `expand[]` ← `Expand`, `include[]` ← `Include`
- **Returns**: `TaxFormStatus`
- **Result**: `Task<ApiResult<TaxFormStatus, GetV1TaxFormStatusesByIdError>> GetV1TaxFormStatusesByIdAsResult(GetV1TaxFormStatusesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1TaxFormStatusesByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1TaxFormStatusesByIdRequest` | `src/AffiliaterailCom/Requests/TaxForms/GetV1TaxFormStatusesByIdRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `TaxFormStatus` | `src/AffiliaterailCom/Models/TaxFormStatus.cs` |
| `GetV1TaxFormStatusesByIdError` | `src/AffiliaterailCom/Errors/GetV1TaxFormStatusesByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

