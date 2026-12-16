<!-- Generated file — do not edit; regenerated with the SDK. -->

# RecruitAffiliatesWebhooks — operations

Accessor: `client.RecruitAffiliatesWebhooks` · Source: `src/AffiliaterailCom/Api/RecruitAffiliatesWebhooks.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteV1FinderWebhookEndpointsById

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteV1FinderWebhookEndpointsById(DeleteV1FinderWebhookEndpointsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FinderWebhookDeleted`
- **Result**: `Task<ApiResult<FinderWebhookDeleted, DeleteV1FinderWebhookEndpointsByIdError>> DeleteV1FinderWebhookEndpointsByIdAsResult(DeleteV1FinderWebhookEndpointsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteV1FinderWebhookEndpointsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteV1FinderWebhookEndpointsByIdRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesWebhooks/DeleteV1FinderWebhookEndpointsByIdRequest.cs` |
| `FinderWebhookDeleted` | `src/AffiliaterailCom/Models/FinderWebhookDeleted.cs` |
| `DeleteV1FinderWebhookEndpointsByIdError` | `src/AffiliaterailCom/Errors/DeleteV1FinderWebhookEndpointsByIdError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderWebhookEndpoints

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderWebhookEndpoints(GetV1FinderWebhookEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `FinderWebhookEndpointPage`
- **Result**: `Task<ApiResult<FinderWebhookEndpointPage, GetV1FinderWebhookEndpointsError>> GetV1FinderWebhookEndpointsAsResult(GetV1FinderWebhookEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderWebhookEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderWebhookEndpointsRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesWebhooks/GetV1FinderWebhookEndpointsRequest.cs` |
| `FinderWebhookEndpointPage` | `src/AffiliaterailCom/Models/FinderWebhookEndpointPage.cs` |
| `GetV1FinderWebhookEndpointsError` | `src/AffiliaterailCom/Errors/GetV1FinderWebhookEndpointsError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderWebhookEndpointsById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderWebhookEndpointsById(GetV1FinderWebhookEndpointsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FinderWebhookEndpoint`
- **Result**: `Task<ApiResult<FinderWebhookEndpoint, GetV1FinderWebhookEndpointsByIdError>> GetV1FinderWebhookEndpointsByIdAsResult(GetV1FinderWebhookEndpointsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderWebhookEndpointsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderWebhookEndpointsByIdRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesWebhooks/GetV1FinderWebhookEndpointsByIdRequest.cs` |
| `FinderWebhookEndpoint` | `src/AffiliaterailCom/Models/FinderWebhookEndpoint.cs` |
| `GetV1FinderWebhookEndpointsByIdError` | `src/AffiliaterailCom/Errors/GetV1FinderWebhookEndpointsByIdError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### GetV1FinderWebhookEndpointsByIdDeliveries

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1FinderWebhookEndpointsByIdDeliveries(GetV1FinderWebhookEndpointsByIdDeliveriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `FinderWebhookDeliveryPage`
- **Result**: `Task<ApiResult<FinderWebhookDeliveryPage, GetV1FinderWebhookEndpointsByIdDeliveriesError>> GetV1FinderWebhookEndpointsByIdDeliveriesAsResult(GetV1FinderWebhookEndpointsByIdDeliveriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1FinderWebhookEndpointsByIdDeliveriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1FinderWebhookEndpointsByIdDeliveriesRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesWebhooks/GetV1FinderWebhookEndpointsByIdDeliveriesRequest.cs` |
| `FinderWebhookDeliveryPage` | `src/AffiliaterailCom/Models/FinderWebhookDeliveryPage.cs` |
| `GetV1FinderWebhookEndpointsByIdDeliveriesError` | `src/AffiliaterailCom/Errors/GetV1FinderWebhookEndpointsByIdDeliveriesError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderWebhookDeliveriesByIdReplay

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderWebhookDeliveriesByIdReplay(PostV1FinderWebhookDeliveriesByIdReplayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FinderWebhookReplay`
- **Result**: `Task<ApiResult<FinderWebhookReplay, PostV1FinderWebhookDeliveriesByIdReplayError>> PostV1FinderWebhookDeliveriesByIdReplayAsResult(PostV1FinderWebhookDeliveriesByIdReplayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderWebhookDeliveriesByIdReplayError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderWebhookDeliveriesByIdReplayRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesWebhooks/PostV1FinderWebhookDeliveriesByIdReplayRequest.cs` |
| `FinderWebhookReplay` | `src/AffiliaterailCom/Models/FinderWebhookReplay.cs` |
| `PostV1FinderWebhookDeliveriesByIdReplayError` | `src/AffiliaterailCom/Errors/PostV1FinderWebhookDeliveriesByIdReplayError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderWebhookEndpoints

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderWebhookEndpoints(PostV1FinderWebhookEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `FinderWebhookEndpointWithSecret`
- **Result**: `Task<ApiResult<FinderWebhookEndpointWithSecret, PostV1FinderWebhookEndpointsError>> PostV1FinderWebhookEndpointsAsResult(PostV1FinderWebhookEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderWebhookEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderWebhookEndpointsRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesWebhooks/PostV1FinderWebhookEndpointsRequest.cs` |
| `FinderWebhookEndpointCreate` | `src/AffiliaterailCom/Models/FinderWebhookEndpointCreate.cs` |
| `FinderWebhookEndpointWithSecret` | `src/AffiliaterailCom/Models/FinderWebhookEndpointWithSecret.cs` |
| `PostV1FinderWebhookEndpointsError` | `src/AffiliaterailCom/Errors/PostV1FinderWebhookEndpointsError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderWebhookEndpointsById

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderWebhookEndpointsById(PostV1FinderWebhookEndpointsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `FinderWebhookEndpoint`
- **Result**: `Task<ApiResult<FinderWebhookEndpoint, PostV1FinderWebhookEndpointsByIdError>> PostV1FinderWebhookEndpointsByIdAsResult(PostV1FinderWebhookEndpointsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderWebhookEndpointsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderWebhookEndpointsByIdRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesWebhooks/PostV1FinderWebhookEndpointsByIdRequest.cs` |
| `FinderWebhookEndpointUpdate` | `src/AffiliaterailCom/Models/FinderWebhookEndpointUpdate.cs` |
| `FinderWebhookEndpoint` | `src/AffiliaterailCom/Models/FinderWebhookEndpoint.cs` |
| `PostV1FinderWebhookEndpointsByIdError` | `src/AffiliaterailCom/Errors/PostV1FinderWebhookEndpointsByIdError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderWebhookEndpointsByIdRotateSecret

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderWebhookEndpointsByIdRotateSecret(PostV1FinderWebhookEndpointsByIdRotateSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FinderWebhookEndpointWithSecret`
- **Result**: `Task<ApiResult<FinderWebhookEndpointWithSecret, PostV1FinderWebhookEndpointsByIdRotateSecretError>> PostV1FinderWebhookEndpointsByIdRotateSecretAsResult(PostV1FinderWebhookEndpointsByIdRotateSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderWebhookEndpointsByIdRotateSecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderWebhookEndpointsByIdRotateSecretRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesWebhooks/PostV1FinderWebhookEndpointsByIdRotateSecretRequest.cs` |
| `FinderWebhookEndpointWithSecret` | `src/AffiliaterailCom/Models/FinderWebhookEndpointWithSecret.cs` |
| `PostV1FinderWebhookEndpointsByIdRotateSecretError` | `src/AffiliaterailCom/Errors/PostV1FinderWebhookEndpointsByIdRotateSecretError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

### PostV1FinderWebhookEndpointsByIdTest

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1FinderWebhookEndpointsByIdTest(PostV1FinderWebhookEndpointsByIdTestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `FinderWebhookTestResult`
- **Result**: `Task<ApiResult<FinderWebhookTestResult, PostV1FinderWebhookEndpointsByIdTestError>> PostV1FinderWebhookEndpointsByIdTestAsResult(PostV1FinderWebhookEndpointsByIdTestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1FinderWebhookEndpointsByIdTestError>` — **Case A (typed)**
- **Error accessors**: `TryGetFinderError([NotNullWhen(true)] out FinderError? value)` [400, 401, 402, 403, 404, 409, 422, 429, 501] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1FinderWebhookEndpointsByIdTestRequest` | `src/AffiliaterailCom/Requests/RecruitAffiliatesWebhooks/PostV1FinderWebhookEndpointsByIdTestRequest.cs` |
| `FinderWebhookTest` | `src/AffiliaterailCom/Models/FinderWebhookTest.cs` |
| `FinderWebhookTestResult` | `src/AffiliaterailCom/Models/FinderWebhookTestResult.cs` |
| `PostV1FinderWebhookEndpointsByIdTestError` | `src/AffiliaterailCom/Errors/PostV1FinderWebhookEndpointsByIdTestError.cs` |
| `FinderError` | `src/AffiliaterailCom/Models/FinderError.cs` |

