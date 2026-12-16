<!-- Generated file — do not edit; regenerated with the SDK. -->

# RecruitAffiliatesAi — operations

Accessor: `client.RecruitAffiliatesAi` · Source: `src/AffiliaterailCom/Api/RecruitAffiliatesAi.cs` · 50 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetV1FinderActivity

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderActivity(GetV1FinderActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `brand_id` ← `BrandId`, `verb` ← `Verb`, `actor` ← `Actor`, `prospect_id` ← `ProspectId`, `since` ← `Since`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `FinderActivityPage`
- **Result**: `Task<ApiResult<FinderActivityPage, GetV1FinderActivityError>> GetV1FinderActivityAsResult(GetV1FinderActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderActivityError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderActivityRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderActivityRequest.cs` |
| `FinderActivityPage` | `src/AffiliaterailCom/Models/FinderActivityPage.cs` |
| `GetV1FinderActivityError` | `src/AffiliaterailCom/Errors/GetV1FinderActivityError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderBrands

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderBrands(GetV1FinderBrandsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `FinderBrandPage`
- **Result**: `Task<ApiResult<FinderBrandPage, GetV1FinderBrandsError>> GetV1FinderBrandsAsResult(GetV1FinderBrandsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderBrandsError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderBrandsRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderBrandsRequest.cs` |
| `FinderBrandPage` | `src/AffiliaterailCom/Models/FinderBrandPage.cs` |
| `GetV1FinderBrandsError` | `src/AffiliaterailCom/Errors/GetV1FinderBrandsError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderBrandsById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderBrandsById(GetV1FinderBrandsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FinderBrandDetail`
- **Result**: `Task<ApiResult<FinderBrandDetail, GetV1FinderBrandsByIdError>> GetV1FinderBrandsByIdAsResult(GetV1FinderBrandsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderBrandsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderBrandsByIdRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderBrandsByIdRequest.cs` |
| `FinderBrandDetail` | `src/AffiliaterailCom/Models/FinderBrandDetail.cs` |
| `GetV1FinderBrandsByIdError` | `src/AffiliaterailCom/Errors/GetV1FinderBrandsByIdError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderCampaigns

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderCampaigns(GetV1FinderCampaignsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `brand_id` ← `BrandId`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `FinderCampaignPage`
- **Result**: `Task<ApiResult<FinderCampaignPage, GetV1FinderCampaignsError>> GetV1FinderCampaignsAsResult(GetV1FinderCampaignsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderCampaignsError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderCampaignsRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderCampaignsRequest.cs` |
| `FinderCampaignPage` | `src/AffiliaterailCom/Models/FinderCampaignPage.cs` |
| `GetV1FinderCampaignsError` | `src/AffiliaterailCom/Errors/GetV1FinderCampaignsError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderCampaignsById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderCampaignsById(GetV1FinderCampaignsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FinderCampaignDetail`
- **Result**: `Task<ApiResult<FinderCampaignDetail, GetV1FinderCampaignsByIdError>> GetV1FinderCampaignsByIdAsResult(GetV1FinderCampaignsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderCampaignsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderCampaignsByIdRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderCampaignsByIdRequest.cs` |
| `FinderCampaignDetail` | `src/AffiliaterailCom/Models/FinderCampaignDetail.cs` |
| `GetV1FinderCampaignsByIdError` | `src/AffiliaterailCom/Errors/GetV1FinderCampaignsByIdError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderCredits

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderCredits(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `FinderCredits`
- **Result**: `Task<ApiResult<FinderCredits, GetV1FinderCreditsError>> GetV1FinderCreditsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderCreditsError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `FinderCredits` | `src/AffiliaterailCom/Models/FinderCredits.cs` |
| `GetV1FinderCreditsError` | `src/AffiliaterailCom/Errors/GetV1FinderCreditsError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderCreditsLedger

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderCreditsLedger(GetV1FinderCreditsLedgerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `kind` ← `Kind`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `FinderCreditEntryPage`
- **Result**: `Task<ApiResult<FinderCreditEntryPage, GetV1FinderCreditsLedgerError>> GetV1FinderCreditsLedgerAsResult(GetV1FinderCreditsLedgerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderCreditsLedgerError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderCreditsLedgerRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderCreditsLedgerRequest.cs` |
| `KindSearch` | `src/AffiliaterailCom/Models/Enums/KindSearch.cs` |
| `FinderCreditEntryPage` | `src/AffiliaterailCom/Models/FinderCreditEntryPage.cs` |
| `GetV1FinderCreditsLedgerError` | `src/AffiliaterailCom/Errors/GetV1FinderCreditsLedgerError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderDeals

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderDeals(GetV1FinderDealsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `brand_id` ← `BrandId`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `FinderDealPage`
- **Result**: `Task<ApiResult<FinderDealPage, GetV1FinderDealsError>> GetV1FinderDealsAsResult(GetV1FinderDealsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderDealsError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderDealsRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderDealsRequest.cs` |
| `FinderDealPage` | `src/AffiliaterailCom/Models/FinderDealPage.cs` |
| `GetV1FinderDealsError` | `src/AffiliaterailCom/Errors/GetV1FinderDealsError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderDealsById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderDealsById(GetV1FinderDealsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FinderDealDetail`
- **Result**: `Task<ApiResult<FinderDealDetail, GetV1FinderDealsByIdError>> GetV1FinderDealsByIdAsResult(GetV1FinderDealsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderDealsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderDealsByIdRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderDealsByIdRequest.cs` |
| `FinderDealDetail` | `src/AffiliaterailCom/Models/FinderDealDetail.cs` |
| `GetV1FinderDealsByIdError` | `src/AffiliaterailCom/Errors/GetV1FinderDealsByIdError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderExclusions

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderExclusions(GetV1FinderExclusionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `brand_id` ← `BrandId`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `FinderExclusionPage`
- **Result**: `Task<ApiResult<FinderExclusionPage, GetV1FinderExclusionsError>> GetV1FinderExclusionsAsResult(GetV1FinderExclusionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderExclusionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderExclusionsRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderExclusionsRequest.cs` |
| `FinderExclusionPage` | `src/AffiliaterailCom/Models/FinderExclusionPage.cs` |
| `GetV1FinderExclusionsError` | `src/AffiliaterailCom/Errors/GetV1FinderExclusionsError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderLanes

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderLanes(GetV1FinderLanesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `brand_id` ← `BrandId`, `stage` ← `Stage`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `FinderLanePage`
- **Result**: `Task<ApiResult<FinderLanePage, GetV1FinderLanesError>> GetV1FinderLanesAsResult(GetV1FinderLanesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderLanesError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderLanesRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderLanesRequest.cs` |
| `StageGetV1FinderLanes` | `src/AffiliaterailCom/Models/Enums/StageGetV1FinderLanes.cs` |
| `FinderLanePage` | `src/AffiliaterailCom/Models/FinderLanePage.cs` |
| `GetV1FinderLanesError` | `src/AffiliaterailCom/Errors/GetV1FinderLanesError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderLists

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderLists(GetV1FinderListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `brand_id` ← `BrandId`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `FinderListPage`
- **Result**: `Task<ApiResult<FinderListPage, GetV1FinderListsError>> GetV1FinderListsAsResult(GetV1FinderListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderListsError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderListsRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderListsRequest.cs` |
| `FinderListPage` | `src/AffiliaterailCom/Models/FinderListPage.cs` |
| `GetV1FinderListsError` | `src/AffiliaterailCom/Errors/GetV1FinderListsError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderNotifications

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderNotifications(GetV1FinderNotificationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `user_id` ← `UserId`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `FinderNotificationPage`
- **Result**: `Task<ApiResult<FinderNotificationPage, GetV1FinderNotificationsError>> GetV1FinderNotificationsAsResult(GetV1FinderNotificationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderNotificationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderNotificationsRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderNotificationsRequest.cs` |
| `FinderNotificationPage` | `src/AffiliaterailCom/Models/FinderNotificationPage.cs` |
| `GetV1FinderNotificationsError` | `src/AffiliaterailCom/Errors/GetV1FinderNotificationsError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderPipeline

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderPipeline(GetV1FinderPipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `brand_id` ← `BrandId`, `channel` ← `Channel`, `country` ← `Country`, `assignee` ← `Assignee`, `list_id` ← `ListId`, `tag` ← `Tag`
- **Returns**: `FinderPipeline`
- **Result**: `Task<ApiResult<FinderPipeline, GetV1FinderPipelineError>> GetV1FinderPipelineAsResult(GetV1FinderPipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderPipelineError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderPipelineRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderPipelineRequest.cs` |
| `Channel` | `src/AffiliaterailCom/Models/Enums/Channel.cs` |
| `FinderPipeline` | `src/AffiliaterailCom/Models/FinderPipeline.cs` |
| `GetV1FinderPipelineError` | `src/AffiliaterailCom/Errors/GetV1FinderPipelineError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderProspects

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderProspects(GetV1FinderProspectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `brand_id` ← `BrandId`, `view` ← `View`, `channel` ← `Channel`, `fit` ← `Fit`, `search` ← `Search`, `country` ← `Country`, `language` ← `Language`, `competitor` ← `Competitor`, `stage` ← `Stage`, `has_email` ← `HasEmail`, `assignee` ← `Assignee`, `list_id` ← `ListId`, `sort` ← `Sort`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `FinderProspectPage`
- **Result**: `Task<ApiResult<FinderProspectPage, GetV1FinderProspectsError>> GetV1FinderProspectsAsResult(GetV1FinderProspectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderProspectsError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderProspectsRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderProspectsRequest.cs` |
| `View` | `src/AffiliaterailCom/Models/Enums/View.cs` |
| `Channel` | `src/AffiliaterailCom/Models/Enums/Channel.cs` |
| `Fit` | `src/AffiliaterailCom/Models/Enums/Fit.cs` |
| `Stage` | `src/AffiliaterailCom/Models/Enums/Stage.cs` |
| `HasEmail` | `src/AffiliaterailCom/Models/Enums/HasEmail.cs` |
| `Sort` | `src/AffiliaterailCom/Models/Enums/Sort.cs` |
| `FinderProspectPage` | `src/AffiliaterailCom/Models/FinderProspectPage.cs` |
| `GetV1FinderProspectsError` | `src/AffiliaterailCom/Errors/GetV1FinderProspectsError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderProspectsById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderProspectsById(GetV1FinderProspectsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FinderProspectDetail`
- **Result**: `Task<ApiResult<FinderProspectDetail, GetV1FinderProspectsByIdError>> GetV1FinderProspectsByIdAsResult(GetV1FinderProspectsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderProspectsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderProspectsByIdRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderProspectsByIdRequest.cs` |
| `FinderProspectDetail` | `src/AffiliaterailCom/Models/FinderProspectDetail.cs` |
| `GetV1FinderProspectsByIdError` | `src/AffiliaterailCom/Errors/GetV1FinderProspectsByIdError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderProspectsByIdActivity

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderProspectsByIdActivity(GetV1FinderProspectsByIdActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `verb` ← `Verb`, `since` ← `Since`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `FinderActivityPage`
- **Result**: `Task<ApiResult<FinderActivityPage, GetV1FinderProspectsByIdActivityError>> GetV1FinderProspectsByIdActivityAsResult(GetV1FinderProspectsByIdActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderProspectsByIdActivityError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderProspectsByIdActivityRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderProspectsByIdActivityRequest.cs` |
| `FinderActivityPage` | `src/AffiliaterailCom/Models/FinderActivityPage.cs` |
| `GetV1FinderProspectsByIdActivityError` | `src/AffiliaterailCom/Errors/GetV1FinderProspectsByIdActivityError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderProspectsByIdNotes

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderProspectsByIdNotes(GetV1FinderProspectsByIdNotesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `FinderNotePage`
- **Result**: `Task<ApiResult<FinderNotePage, GetV1FinderProspectsByIdNotesError>> GetV1FinderProspectsByIdNotesAsResult(GetV1FinderProspectsByIdNotesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderProspectsByIdNotesError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderProspectsByIdNotesRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderProspectsByIdNotesRequest.cs` |
| `FinderNotePage` | `src/AffiliaterailCom/Models/FinderNotePage.cs` |
| `GetV1FinderProspectsByIdNotesError` | `src/AffiliaterailCom/Errors/GetV1FinderProspectsByIdNotesError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderRequests

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderRequests(GetV1FinderRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `FinderRequestPage`
- **Result**: `Task<ApiResult<FinderRequestPage, GetV1FinderRequestsError>> GetV1FinderRequestsAsResult(GetV1FinderRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderRequestsError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderRequestsRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderRequestsRequest.cs` |
| `FinderRequestPage` | `src/AffiliaterailCom/Models/FinderRequestPage.cs` |
| `GetV1FinderRequestsError` | `src/AffiliaterailCom/Errors/GetV1FinderRequestsError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderSaved

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderSaved(GetV1FinderSavedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `brand_id` ← `BrandId`, `view` ← `View`, `channel` ← `Channel`, `fit` ← `Fit`, `search` ← `Search`, `country` ← `Country`, `language` ← `Language`, `competitor` ← `Competitor`, `stage` ← `Stage`, `has_email` ← `HasEmail`, `assignee` ← `Assignee`, `list_id` ← `ListId`, `sort` ← `Sort`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `FinderSavedProspectPage`
- **Result**: `Task<ApiResult<FinderSavedProspectPage, GetV1FinderSavedError>> GetV1FinderSavedAsResult(GetV1FinderSavedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderSavedError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderSavedRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderSavedRequest.cs` |
| `ViewGetV1FinderSaved` | `src/AffiliaterailCom/Models/Enums/ViewGetV1FinderSaved.cs` |
| `Channel` | `src/AffiliaterailCom/Models/Enums/Channel.cs` |
| `Fit` | `src/AffiliaterailCom/Models/Enums/Fit.cs` |
| `Stage` | `src/AffiliaterailCom/Models/Enums/Stage.cs` |
| `HasEmail` | `src/AffiliaterailCom/Models/Enums/HasEmail.cs` |
| `Sort` | `src/AffiliaterailCom/Models/Enums/Sort.cs` |
| `FinderSavedProspectPage` | `src/AffiliaterailCom/Models/FinderSavedProspectPage.cs` |
| `GetV1FinderSavedError` | `src/AffiliaterailCom/Errors/GetV1FinderSavedError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderSearches

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderSearches(GetV1FinderSearchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `brand_id` ← `BrandId`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `FinderSearchPage`
- **Result**: `Task<ApiResult<FinderSearchPage, GetV1FinderSearchesError>> GetV1FinderSearchesAsResult(GetV1FinderSearchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderSearchesError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderSearchesRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderSearchesRequest.cs` |
| `FinderSearchPage` | `src/AffiliaterailCom/Models/FinderSearchPage.cs` |
| `GetV1FinderSearchesError` | `src/AffiliaterailCom/Errors/GetV1FinderSearchesError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderSearchesById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderSearchesById(GetV1FinderSearchesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FinderSearch`
- **Result**: `Task<ApiResult<FinderSearch, GetV1FinderSearchesByIdError>> GetV1FinderSearchesByIdAsResult(GetV1FinderSearchesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderSearchesByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderSearchesByIdRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderSearchesByIdRequest.cs` |
| `FinderSearch` | `src/AffiliaterailCom/Models/FinderSearch.cs` |
| `GetV1FinderSearchesByIdError` | `src/AffiliaterailCom/Errors/GetV1FinderSearchesByIdError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderSegments

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderSegments(GetV1FinderSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `brand_id` ← `BrandId`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `FinderSegmentPage`
- **Result**: `Task<ApiResult<FinderSegmentPage, GetV1FinderSegmentsError>> GetV1FinderSegmentsAsResult(GetV1FinderSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderSegmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderSegmentsRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderSegmentsRequest.cs` |
| `FinderSegmentPage` | `src/AffiliaterailCom/Models/FinderSegmentPage.cs` |
| `GetV1FinderSegmentsError` | `src/AffiliaterailCom/Errors/GetV1FinderSegmentsError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderSegmentsByIdMembers

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderSegmentsByIdMembers(GetV1FinderSegmentsByIdMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `sort` ← `Sort`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `FinderProspectPage`
- **Result**: `Task<ApiResult<FinderProspectPage, GetV1FinderSegmentsByIdMembersError>> GetV1FinderSegmentsByIdMembersAsResult(GetV1FinderSegmentsByIdMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderSegmentsByIdMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderSegmentsByIdMembersRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderSegmentsByIdMembersRequest.cs` |
| `Sort` | `src/AffiliaterailCom/Models/Enums/Sort.cs` |
| `FinderProspectPage` | `src/AffiliaterailCom/Models/FinderProspectPage.cs` |
| `GetV1FinderSegmentsByIdMembersError` | `src/AffiliaterailCom/Errors/GetV1FinderSegmentsByIdMembersError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderSettings

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderSettings(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `FinderSettings`
- **Result**: `Task<ApiResult<FinderSettings, GetV1FinderSettingsError>> GetV1FinderSettingsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `FinderSettings` | `src/AffiliaterailCom/Models/FinderSettings.cs` |
| `GetV1FinderSettingsError` | `src/AffiliaterailCom/Errors/GetV1FinderSettingsError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderTeam

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderTeam(GetV1FinderTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `FinderTeamMemberPage`
- **Result**: `Task<ApiResult<FinderTeamMemberPage, GetV1FinderTeamError>> GetV1FinderTeamAsResult(GetV1FinderTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderTeamRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderTeamRequest.cs` |
| `FinderTeamMemberPage` | `src/AffiliaterailCom/Models/FinderTeamMemberPage.cs` |
| `GetV1FinderTeamError` | `src/AffiliaterailCom/Errors/GetV1FinderTeamError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderThreads

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderThreads(GetV1FinderThreadsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `view` ← `View`, `filter` ← `Filter`, `inbox_id` ← `InboxId`, `owner_user_id` ← `OwnerUserId`, `stage` ← `Stage`, `campaign_id` ← `CampaignId`, `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `FinderThreadPage`
- **Result**: `Task<ApiResult<FinderThreadPage, GetV1FinderThreadsError>> GetV1FinderThreadsAsResult(GetV1FinderThreadsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderThreadsError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderThreadsRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderThreadsRequest.cs` |
| `ViewGetV1FinderThreads` | `src/AffiliaterailCom/Models/Enums/ViewGetV1FinderThreads.cs` |
| `Filter` | `src/AffiliaterailCom/Models/Enums/Filter.cs` |
| `Stage` | `src/AffiliaterailCom/Models/Enums/Stage.cs` |
| `FinderThreadPage` | `src/AffiliaterailCom/Models/FinderThreadPage.cs` |
| `GetV1FinderThreadsError` | `src/AffiliaterailCom/Errors/GetV1FinderThreadsError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderThreadsById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderThreadsById(GetV1FinderThreadsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FinderThreadDetail`
- **Result**: `Task<ApiResult<FinderThreadDetail, GetV1FinderThreadsByIdError>> GetV1FinderThreadsByIdAsResult(GetV1FinderThreadsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderThreadsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderThreadsByIdRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderThreadsByIdRequest.cs` |
| `FinderThreadDetail` | `src/AffiliaterailCom/Models/FinderThreadDetail.cs` |
| `GetV1FinderThreadsByIdError` | `src/AffiliaterailCom/Errors/GetV1FinderThreadsByIdError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderAsk

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderAsk(PostV1FinderAskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `FinderAsk`
- **Result**: `Task<ApiResult<FinderAsk, PostV1FinderAskError>> PostV1FinderAskAsResult(PostV1FinderAskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderAskError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderAskRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderAskRequest.cs` |
| `FinderAskCreate` | `src/AffiliaterailCom/Models/FinderAskCreate.cs` |
| `FinderAsk` | `src/AffiliaterailCom/Models/FinderAsk.cs` |
| `PostV1FinderAskError` | `src/AffiliaterailCom/Errors/PostV1FinderAskError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderBrandsById

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderBrandsById(PostV1FinderBrandsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `FinderBrand`
- **Result**: `Task<ApiResult<FinderBrand, PostV1FinderBrandsByIdError>> PostV1FinderBrandsByIdAsResult(PostV1FinderBrandsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderBrandsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderBrandsByIdRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderBrandsByIdRequest.cs` |
| `FinderBrandUpdate` | `src/AffiliaterailCom/Models/FinderBrandUpdate.cs` |
| `FinderBrand` | `src/AffiliaterailCom/Models/FinderBrand.cs` |
| `PostV1FinderBrandsByIdError` | `src/AffiliaterailCom/Errors/PostV1FinderBrandsByIdError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderCampaigns

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderCampaigns(PostV1FinderCampaignsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `FinderCampaignDetail`
- **Result**: `Task<ApiResult<FinderCampaignDetail, PostV1FinderCampaignsError>> PostV1FinderCampaignsAsResult(PostV1FinderCampaignsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderCampaignsError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderCampaignsRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderCampaignsRequest.cs` |
| `FinderCampaignCreate` | `src/AffiliaterailCom/Models/FinderCampaignCreate.cs` |
| `FinderCampaignDetail` | `src/AffiliaterailCom/Models/FinderCampaignDetail.cs` |
| `PostV1FinderCampaignsError` | `src/AffiliaterailCom/Errors/PostV1FinderCampaignsError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderCampaignsByIdPause

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderCampaignsByIdPause(PostV1FinderCampaignsByIdPauseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FinderCampaignDetail`
- **Result**: `Task<ApiResult<FinderCampaignDetail, PostV1FinderCampaignsByIdPauseError>> PostV1FinderCampaignsByIdPauseAsResult(PostV1FinderCampaignsByIdPauseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderCampaignsByIdPauseError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderCampaignsByIdPauseRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderCampaignsByIdPauseRequest.cs` |
| `FinderCampaignDetail` | `src/AffiliaterailCom/Models/FinderCampaignDetail.cs` |
| `PostV1FinderCampaignsByIdPauseError` | `src/AffiliaterailCom/Errors/PostV1FinderCampaignsByIdPauseError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderCampaignsByIdResume

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderCampaignsByIdResume(PostV1FinderCampaignsByIdResumeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FinderCampaignDetail`
- **Result**: `Task<ApiResult<FinderCampaignDetail, PostV1FinderCampaignsByIdResumeError>> PostV1FinderCampaignsByIdResumeAsResult(PostV1FinderCampaignsByIdResumeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderCampaignsByIdResumeError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderCampaignsByIdResumeRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderCampaignsByIdResumeRequest.cs` |
| `FinderCampaignDetail` | `src/AffiliaterailCom/Models/FinderCampaignDetail.cs` |
| `PostV1FinderCampaignsByIdResumeError` | `src/AffiliaterailCom/Errors/PostV1FinderCampaignsByIdResumeError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderCampaignsByIdStop

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderCampaignsByIdStop(PostV1FinderCampaignsByIdStopRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FinderCampaignDetail`
- **Result**: `Task<ApiResult<FinderCampaignDetail, PostV1FinderCampaignsByIdStopError>> PostV1FinderCampaignsByIdStopAsResult(PostV1FinderCampaignsByIdStopRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderCampaignsByIdStopError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderCampaignsByIdStopRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderCampaignsByIdStopRequest.cs` |
| `FinderCampaignDetail` | `src/AffiliaterailCom/Models/FinderCampaignDetail.cs` |
| `PostV1FinderCampaignsByIdStopError` | `src/AffiliaterailCom/Errors/PostV1FinderCampaignsByIdStopError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderDeals

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderDeals(PostV1FinderDealsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `FinderDealDetail`
- **Result**: `Task<ApiResult<FinderDealDetail, PostV1FinderDealsError>> PostV1FinderDealsAsResult(PostV1FinderDealsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderDealsError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderDealsRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderDealsRequest.cs` |
| `FinderDealCreate` | `src/AffiliaterailCom/Models/FinderDealCreate.cs` |
| `FinderDealDetail` | `src/AffiliaterailCom/Models/FinderDealDetail.cs` |
| `PostV1FinderDealsError` | `src/AffiliaterailCom/Errors/PostV1FinderDealsError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderDealsById

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderDealsById(PostV1FinderDealsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `FinderDealDetail`
- **Result**: `Task<ApiResult<FinderDealDetail, PostV1FinderDealsByIdError>> PostV1FinderDealsByIdAsResult(PostV1FinderDealsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderDealsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderDealsByIdRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderDealsByIdRequest.cs` |
| `FinderDealUpdate` | `src/AffiliaterailCom/Models/FinderDealUpdate.cs` |
| `FinderDealDetail` | `src/AffiliaterailCom/Models/FinderDealDetail.cs` |
| `PostV1FinderDealsByIdError` | `src/AffiliaterailCom/Errors/PostV1FinderDealsByIdError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderExclusions

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderExclusions(PostV1FinderExclusionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `FinderExclusionResult`
- **Result**: `Task<ApiResult<FinderExclusionResult, PostV1FinderExclusionsError>> PostV1FinderExclusionsAsResult(PostV1FinderExclusionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderExclusionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderExclusionsRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderExclusionsRequest.cs` |
| `FinderExclusionCreate` | `src/AffiliaterailCom/Models/FinderExclusionCreate.cs` |
| `FinderExclusionResult` | `src/AffiliaterailCom/Models/FinderExclusionResult.cs` |
| `PostV1FinderExclusionsError` | `src/AffiliaterailCom/Errors/PostV1FinderExclusionsError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderLists

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderLists(PostV1FinderListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `FinderList`
- **Result**: `Task<ApiResult<FinderList, PostV1FinderListsError>> PostV1FinderListsAsResult(PostV1FinderListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderListsError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderListsRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderListsRequest.cs` |
| `FinderListCreate` | `src/AffiliaterailCom/Models/FinderListCreate.cs` |
| `FinderList` | `src/AffiliaterailCom/Models/FinderList.cs` |
| `PostV1FinderListsError` | `src/AffiliaterailCom/Errors/PostV1FinderListsError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderListsByIdMembers

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderListsByIdMembers(PostV1FinderListsByIdMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `FinderListMembersResult`
- **Result**: `Task<ApiResult<FinderListMembersResult, PostV1FinderListsByIdMembersError>> PostV1FinderListsByIdMembersAsResult(PostV1FinderListsByIdMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderListsByIdMembersError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderListsByIdMembersRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderListsByIdMembersRequest.cs` |
| `FinderListMembers` | `src/AffiliaterailCom/Models/FinderListMembers.cs` |
| `FinderListMembersResult` | `src/AffiliaterailCom/Models/FinderListMembersResult.cs` |
| `PostV1FinderListsByIdMembersError` | `src/AffiliaterailCom/Errors/PostV1FinderListsByIdMembersError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderPipelineByDiscoveryIdLane

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderPipelineByDiscoveryIdLane(PostV1FinderPipelineByDiscoveryIdLaneRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DiscoveryId`, `Body`
- **Returns**: `FinderLaneResult`
- **Result**: `Task<ApiResult<FinderLaneResult, PostV1FinderPipelineByDiscoveryIdLaneError>> PostV1FinderPipelineByDiscoveryIdLaneAsResult(PostV1FinderPipelineByDiscoveryIdLaneRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderPipelineByDiscoveryIdLaneError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderPipelineByDiscoveryIdLaneRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderPipelineByDiscoveryIdLaneRequest.cs` |
| `FinderLanePlacement` | `src/AffiliaterailCom/Models/FinderLanePlacement.cs` |
| `FinderLaneResult` | `src/AffiliaterailCom/Models/FinderLaneResult.cs` |
| `PostV1FinderPipelineByDiscoveryIdLaneError` | `src/AffiliaterailCom/Errors/PostV1FinderPipelineByDiscoveryIdLaneError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderPipelineByDiscoveryIdStage

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderPipelineByDiscoveryIdStage(PostV1FinderPipelineByDiscoveryIdStageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DiscoveryId`, `Body`
- **Returns**: `FinderStageResult`
- **Result**: `Task<ApiResult<FinderStageResult, PostV1FinderPipelineByDiscoveryIdStageError>> PostV1FinderPipelineByDiscoveryIdStageAsResult(PostV1FinderPipelineByDiscoveryIdStageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderPipelineByDiscoveryIdStageError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderPipelineByDiscoveryIdStageRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderPipelineByDiscoveryIdStageRequest.cs` |
| `FinderStageChange` | `src/AffiliaterailCom/Models/FinderStageChange.cs` |
| `FinderStageResult` | `src/AffiliaterailCom/Models/FinderStageResult.cs` |
| `PostV1FinderPipelineByDiscoveryIdStageError` | `src/AffiliaterailCom/Errors/PostV1FinderPipelineByDiscoveryIdStageError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderProspectsById

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderProspectsById(PostV1FinderProspectsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `FinderProspectDetail`
- **Result**: `Task<ApiResult<FinderProspectDetail, PostV1FinderProspectsByIdError>> PostV1FinderProspectsByIdAsResult(PostV1FinderProspectsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderProspectsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderProspectsByIdRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderProspectsByIdRequest.cs` |
| `FinderProspectUpdate` | `src/AffiliaterailCom/Models/FinderProspectUpdate.cs` |
| `FinderProspectDetail` | `src/AffiliaterailCom/Models/FinderProspectDetail.cs` |
| `PostV1FinderProspectsByIdError` | `src/AffiliaterailCom/Errors/PostV1FinderProspectsByIdError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderProspectsByIdNotes

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderProspectsByIdNotes(PostV1FinderProspectsByIdNotesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `FinderNote`
- **Result**: `Task<ApiResult<FinderNote, PostV1FinderProspectsByIdNotesError>> PostV1FinderProspectsByIdNotesAsResult(PostV1FinderProspectsByIdNotesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderProspectsByIdNotesError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderProspectsByIdNotesRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderProspectsByIdNotesRequest.cs` |
| `FinderNoteCreate` | `src/AffiliaterailCom/Models/FinderNoteCreate.cs` |
| `FinderNote` | `src/AffiliaterailCom/Models/FinderNote.cs` |
| `PostV1FinderProspectsByIdNotesError` | `src/AffiliaterailCom/Errors/PostV1FinderProspectsByIdNotesError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderProspectsByIdRevealEmail

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderProspectsByIdRevealEmail(PostV1FinderProspectsByIdRevealEmailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FinderRevealResult`
- **Result**: `Task<ApiResult<FinderRevealResult, PostV1FinderProspectsByIdRevealEmailError>> PostV1FinderProspectsByIdRevealEmailAsResult(PostV1FinderProspectsByIdRevealEmailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderProspectsByIdRevealEmailError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderProspectsByIdRevealEmailRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderProspectsByIdRevealEmailRequest.cs` |
| `FinderRevealResult` | `src/AffiliaterailCom/Models/FinderRevealResult.cs` |
| `PostV1FinderProspectsByIdRevealEmailError` | `src/AffiliaterailCom/Errors/PostV1FinderProspectsByIdRevealEmailError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderProspectsHide

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderProspectsHide(PostV1FinderProspectsHideRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `FinderHideResult`
- **Result**: `Task<ApiResult<FinderHideResult, PostV1FinderProspectsHideError>> PostV1FinderProspectsHideAsResult(PostV1FinderProspectsHideRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderProspectsHideError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderProspectsHideRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderProspectsHideRequest.cs` |
| `FinderProspectHide` | `src/AffiliaterailCom/Models/FinderProspectHide.cs` |
| `FinderHideResult` | `src/AffiliaterailCom/Models/FinderHideResult.cs` |
| `PostV1FinderProspectsHideError` | `src/AffiliaterailCom/Errors/PostV1FinderProspectsHideError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderProspectsRestore

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderProspectsRestore(PostV1FinderProspectsRestoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `FinderRestoreResult`
- **Result**: `Task<ApiResult<FinderRestoreResult, PostV1FinderProspectsRestoreError>> PostV1FinderProspectsRestoreAsResult(PostV1FinderProspectsRestoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderProspectsRestoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderProspectsRestoreRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderProspectsRestoreRequest.cs` |
| `FinderProspectRestore` | `src/AffiliaterailCom/Models/FinderProspectRestore.cs` |
| `FinderRestoreResult` | `src/AffiliaterailCom/Models/FinderRestoreResult.cs` |
| `PostV1FinderProspectsRestoreError` | `src/AffiliaterailCom/Errors/PostV1FinderProspectsRestoreError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderProspectsSave

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderProspectsSave(PostV1FinderProspectsSaveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `FinderSaveResult`
- **Result**: `Task<ApiResult<FinderSaveResult, PostV1FinderProspectsSaveError>> PostV1FinderProspectsSaveAsResult(PostV1FinderProspectsSaveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderProspectsSaveError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderProspectsSaveRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderProspectsSaveRequest.cs` |
| `FinderProspectSave` | `src/AffiliaterailCom/Models/FinderProspectSave.cs` |
| `FinderSaveResult` | `src/AffiliaterailCom/Models/FinderSaveResult.cs` |
| `PostV1FinderProspectsSaveError` | `src/AffiliaterailCom/Errors/PostV1FinderProspectsSaveError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderSearches

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderSearches(PostV1FinderSearchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `FinderSearch`
- **Result**: `Task<ApiResult<FinderSearch, PostV1FinderSearchesError>> PostV1FinderSearchesAsResult(PostV1FinderSearchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderSearchesError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderSearchesRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderSearchesRequest.cs` |
| `FinderSearchCreate` | `src/AffiliaterailCom/Models/FinderSearchCreate.cs` |
| `FinderSearch` | `src/AffiliaterailCom/Models/FinderSearch.cs` |
| `PostV1FinderSearchesError` | `src/AffiliaterailCom/Errors/PostV1FinderSearchesError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderSearchesClone

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderSearchesClone(PostV1FinderSearchesCloneRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `FinderSearch`
- **Result**: `Task<ApiResult<FinderSearch, PostV1FinderSearchesCloneError>> PostV1FinderSearchesCloneAsResult(PostV1FinderSearchesCloneRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderSearchesCloneError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderSearchesCloneRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderSearchesCloneRequest.cs` |
| `FinderCloneSearchCreate` | `src/AffiliaterailCom/Models/FinderCloneSearchCreate.cs` |
| `FinderSearch` | `src/AffiliaterailCom/Models/FinderSearch.cs` |
| `PostV1FinderSearchesCloneError` | `src/AffiliaterailCom/Errors/PostV1FinderSearchesCloneError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderSearchesCloneProfile

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderSearchesCloneProfile(PostV1FinderSearchesCloneProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `FinderCloneProfile`
- **Result**: `Task<ApiResult<FinderCloneProfile, PostV1FinderSearchesCloneProfileError>> PostV1FinderSearchesCloneProfileAsResult(PostV1FinderSearchesCloneProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderSearchesCloneProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderSearchesCloneProfileRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderSearchesCloneProfileRequest.cs` |
| `FinderCloneProfileCreate` | `src/AffiliaterailCom/Models/FinderCloneProfileCreate.cs` |
| `FinderCloneProfile` | `src/AffiliaterailCom/Models/FinderCloneProfile.cs` |
| `PostV1FinderSearchesCloneProfileError` | `src/AffiliaterailCom/Errors/PostV1FinderSearchesCloneProfileError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

