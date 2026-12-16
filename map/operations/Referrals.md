<!-- Generated file — do not edit; regenerated with the SDK. -->

# Referrals — operations

Accessor: `client.Referrals` · Source: `src/AffiliaterailCom/Api/Referrals.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetV1Referrals

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1Referrals(GetV1ReferralsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProgramId`
- **Query params (wire ← C#)**: `program_id` ← `ProgramId`, `limit` ← `Limit`, `starting_after` ← `StartingAfter`, `ending_before` ← `EndingBefore`, `expand[]` ← `Expand`, `include[]` ← `Include`, `partner_id` ← `PartnerId`, `status` ← `Status`
- **Returns**: `ReferralList`
- **Result**: `Task<ApiResult<ReferralList, GetV1ReferralsError>> GetV1ReferralsAsResult(GetV1ReferralsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1ReferralsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1ReferralsRequest` | `src/AffiliaterailCom/Requests/Referrals/GetV1ReferralsRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `StatusAffiliaterailComReferralsApi` | `src/AffiliaterailCom/Models/Enums/StatusAffiliaterailComReferralsApi.cs` |
| `ReferralList` | `src/AffiliaterailCom/Models/ReferralList.cs` |
| `GetV1ReferralsError` | `src/AffiliaterailCom/Errors/GetV1ReferralsError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1ReferralsById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1ReferralsById(GetV1ReferralsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `expand[]` ← `Expand`, `include[]` ← `Include`
- **Returns**: `Referral`
- **Result**: `Task<ApiResult<Referral, GetV1ReferralsByIdError>> GetV1ReferralsByIdAsResult(GetV1ReferralsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1ReferralsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1ReferralsByIdRequest` | `src/AffiliaterailCom/Requests/Referrals/GetV1ReferralsByIdRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `Referral` | `src/AffiliaterailCom/Models/Referral.cs` |
| `GetV1ReferralsByIdError` | `src/AffiliaterailCom/Errors/GetV1ReferralsByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

