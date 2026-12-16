<!-- Generated file — do not edit; regenerated with the SDK. -->

# Partners — operations

Accessor: `client.Partners` · Source: `src/AffiliaterailCom/Api/Partners.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteV1PartnersById

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteV1PartnersById(DeleteV1PartnersByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Deleted`
- **Result**: `Task<ApiResult<Deleted, DeleteV1PartnersByIdError>> DeleteV1PartnersByIdAsResult(DeleteV1PartnersByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteV1PartnersByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteV1PartnersByIdRequest` | `src/AffiliaterailCom/Requests/Partners/DeleteV1PartnersByIdRequest.cs` |
| `Deleted` | `src/AffiliaterailCom/Models/Deleted.cs` |
| `DeleteV1PartnersByIdError` | `src/AffiliaterailCom/Errors/DeleteV1PartnersByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1Partners

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1Partners(GetV1PartnersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProgramId`
- **Query params (wire ← C#)**: `program_id` ← `ProgramId`, `limit` ← `Limit`, `starting_after` ← `StartingAfter`, `ending_before` ← `EndingBefore`, `expand[]` ← `Expand`, `include[]` ← `Include`, `status` ← `Status`, `group_id` ← `GroupId`, `email` ← `Email`, `handle` ← `Handle`, `search` ← `Search`
- **Returns**: `PartnerList`
- **Result**: `Task<ApiResult<PartnerList, GetV1PartnersError>> GetV1PartnersAsResult(GetV1PartnersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1PartnersError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1PartnersRequest` | `src/AffiliaterailCom/Requests/Partners/GetV1PartnersRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `StatusPending` | `src/AffiliaterailCom/Models/Enums/StatusPending.cs` |
| `PartnerList` | `src/AffiliaterailCom/Models/PartnerList.cs` |
| `GetV1PartnersError` | `src/AffiliaterailCom/Errors/GetV1PartnersError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1PartnersById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1PartnersById(GetV1PartnersByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `expand[]` ← `Expand`, `include[]` ← `Include`
- **Returns**: `Partner`
- **Result**: `Task<ApiResult<Partner, GetV1PartnersByIdError>> GetV1PartnersByIdAsResult(GetV1PartnersByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1PartnersByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1PartnersByIdRequest` | `src/AffiliaterailCom/Requests/Partners/GetV1PartnersByIdRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `Partner` | `src/AffiliaterailCom/Models/Partner.cs` |
| `GetV1PartnersByIdError` | `src/AffiliaterailCom/Errors/GetV1PartnersByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1Partners

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1Partners(PostV1PartnersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Partner`
- **Result**: `Task<ApiResult<Partner, PostV1PartnersError>> PostV1PartnersAsResult(PostV1PartnersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1PartnersError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetV1Partners409ErrorPostV1Partners([NotNullWhen(true)] out V1Partners409ErrorPostV1Partners? value)` [409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1PartnersRequest` | `src/AffiliaterailCom/Requests/Partners/PostV1PartnersRequest.cs` |
| `PartnerCreate` | `src/AffiliaterailCom/Models/PartnerCreate.cs` |
| `Partner` | `src/AffiliaterailCom/Models/Partner.cs` |
| `PostV1PartnersError` | `src/AffiliaterailCom/Errors/PostV1PartnersError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |
| `V1Partners409ErrorPostV1Partners` | `src/AffiliaterailCom/Models/V1Partners409ErrorPostV1Partners.cs` |

### PostV1PartnersById

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1PartnersById(PostV1PartnersByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `Partner`
- **Result**: `Task<ApiResult<Partner, PostV1PartnersByIdError>> PostV1PartnersByIdAsResult(PostV1PartnersByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1PartnersByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1PartnersByIdRequest` | `src/AffiliaterailCom/Requests/Partners/PostV1PartnersByIdRequest.cs` |
| `PartnerUpdate` | `src/AffiliaterailCom/Models/PartnerUpdate.cs` |
| `Partner` | `src/AffiliaterailCom/Models/Partner.cs` |
| `PostV1PartnersByIdError` | `src/AffiliaterailCom/Errors/PostV1PartnersByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1PartnersByIdSso

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1PartnersByIdSso(PostV1PartnersByIdSsoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `MagicLink`
- **Result**: `Task<ApiResult<MagicLink, PostV1PartnersByIdSsoError>> PostV1PartnersByIdSsoAsResult(PostV1PartnersByIdSsoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1PartnersByIdSsoError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetJsonElement(out JsonElement value)` [501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1PartnersByIdSsoRequest` | `src/AffiliaterailCom/Requests/Partners/PostV1PartnersByIdSsoRequest.cs` |
| `V1PartnersSsoRequest` | `src/AffiliaterailCom/Models/V1PartnersSsoRequest.cs` |
| `MagicLink` | `src/AffiliaterailCom/Models/MagicLink.cs` |
| `PostV1PartnersByIdSsoError` | `src/AffiliaterailCom/Errors/PostV1PartnersByIdSsoError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

