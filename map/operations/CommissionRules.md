<!-- Generated file — do not edit; regenerated with the SDK. -->

# CommissionRules — operations

Accessor: `client.CommissionRules` · Source: `src/AffiliaterailCom/Api/CommissionRules.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteV1RulesById

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteV1RulesById(DeleteV1RulesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Deleted`
- **Result**: `Task<ApiResult<Deleted, DeleteV1RulesByIdError>> DeleteV1RulesByIdAsResult(DeleteV1RulesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteV1RulesByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteV1RulesByIdRequest` | `src/AffiliaterailCom/Requests/CommissionRules/DeleteV1RulesByIdRequest.cs` |
| `Deleted` | `src/AffiliaterailCom/Models/Deleted.cs` |
| `DeleteV1RulesByIdError` | `src/AffiliaterailCom/Errors/DeleteV1RulesByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1Rules

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1Rules(GetV1RulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProgramId`
- **Query params (wire ← C#)**: `program_id` ← `ProgramId`, `limit` ← `Limit`, `starting_after` ← `StartingAfter`, `ending_before` ← `EndingBefore`, `expand[]` ← `Expand`, `include[]` ← `Include`, `status` ← `Status`, `group_id` ← `GroupId`, `partner_id` ← `PartnerId`
- **Returns**: `RuleList`
- **Result**: `Task<ApiResult<RuleList, GetV1RulesError>> GetV1RulesAsResult(GetV1RulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1RulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1RulesRequest` | `src/AffiliaterailCom/Requests/CommissionRules/GetV1RulesRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `StatusAffiliaterailComCommissionRulesApi` | `src/AffiliaterailCom/Models/Enums/StatusAffiliaterailComCommissionRulesApi.cs` |
| `RuleList` | `src/AffiliaterailCom/Models/RuleList.cs` |
| `GetV1RulesError` | `src/AffiliaterailCom/Errors/GetV1RulesError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1RulesById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1RulesById(GetV1RulesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `expand[]` ← `Expand`, `include[]` ← `Include`
- **Returns**: `Rule`
- **Result**: `Task<ApiResult<Rule, GetV1RulesByIdError>> GetV1RulesByIdAsResult(GetV1RulesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1RulesByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1RulesByIdRequest` | `src/AffiliaterailCom/Requests/CommissionRules/GetV1RulesByIdRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `Rule` | `src/AffiliaterailCom/Models/Rule.cs` |
| `GetV1RulesByIdError` | `src/AffiliaterailCom/Errors/GetV1RulesByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1RulesByIdRevisions

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1RulesByIdRevisions(GetV1RulesByIdRevisionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `limit` ← `Limit`
- **Returns**: `RuleRevisionList`
- **Result**: `Task<ApiResult<RuleRevisionList, GetV1RulesByIdRevisionsError>> GetV1RulesByIdRevisionsAsResult(GetV1RulesByIdRevisionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1RulesByIdRevisionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1RulesByIdRevisionsRequest` | `src/AffiliaterailCom/Requests/CommissionRules/GetV1RulesByIdRevisionsRequest.cs` |
| `RuleRevisionList` | `src/AffiliaterailCom/Models/RuleRevisionList.cs` |
| `GetV1RulesByIdRevisionsError` | `src/AffiliaterailCom/Errors/GetV1RulesByIdRevisionsError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1Rules

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1Rules(PostV1RulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Rule`
- **Result**: `Task<ApiResult<Rule, PostV1RulesError>> PostV1RulesAsResult(PostV1RulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1RulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1RulesRequest` | `src/AffiliaterailCom/Requests/CommissionRules/PostV1RulesRequest.cs` |
| `RuleCreate` | `src/AffiliaterailCom/Models/RuleCreate.cs` |
| `Rule` | `src/AffiliaterailCom/Models/Rule.cs` |
| `PostV1RulesError` | `src/AffiliaterailCom/Errors/PostV1RulesError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1RulesById

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1RulesById(PostV1RulesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `Rule`
- **Result**: `Task<ApiResult<Rule, PostV1RulesByIdError>> PostV1RulesByIdAsResult(PostV1RulesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1RulesByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1RulesByIdRequest` | `src/AffiliaterailCom/Requests/CommissionRules/PostV1RulesByIdRequest.cs` |
| `RuleUpdate` | `src/AffiliaterailCom/Models/RuleUpdate.cs` |
| `Rule` | `src/AffiliaterailCom/Models/Rule.cs` |
| `PostV1RulesByIdError` | `src/AffiliaterailCom/Errors/PostV1RulesByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

