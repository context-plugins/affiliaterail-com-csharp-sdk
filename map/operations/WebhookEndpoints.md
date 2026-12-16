<!-- Generated file — do not edit; regenerated with the SDK. -->

# WebhookEndpoints — operations

Accessor: `client.WebhookEndpoints` · Source: `src/AffiliaterailCom/Api/WebhookEndpoints.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteV1WebhookEndpointsById

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteV1WebhookEndpointsById(DeleteV1WebhookEndpointsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Deleted`
- **Result**: `Task<ApiResult<Deleted, DeleteV1WebhookEndpointsByIdError>> DeleteV1WebhookEndpointsByIdAsResult(DeleteV1WebhookEndpointsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteV1WebhookEndpointsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteV1WebhookEndpointsByIdRequest` | `src/AffiliaterailCom/Requests/WebhookEndpoints/DeleteV1WebhookEndpointsByIdRequest.cs` |
| `Deleted` | `src/AffiliaterailCom/Models/Deleted.cs` |
| `DeleteV1WebhookEndpointsByIdError` | `src/AffiliaterailCom/Errors/DeleteV1WebhookEndpointsByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1WebhookEndpoints

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1WebhookEndpoints(GetV1WebhookEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProgramId`
- **Query params (wire ← C#)**: `program_id` ← `ProgramId`, `limit` ← `Limit`, `starting_after` ← `StartingAfter`, `ending_before` ← `EndingBefore`, `expand[]` ← `Expand`, `include[]` ← `Include`
- **Returns**: `WebhookEndpointList`
- **Result**: `Task<ApiResult<WebhookEndpointList, GetV1WebhookEndpointsError>> GetV1WebhookEndpointsAsResult(GetV1WebhookEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1WebhookEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1WebhookEndpointsRequest` | `src/AffiliaterailCom/Requests/WebhookEndpoints/GetV1WebhookEndpointsRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `WebhookEndpointList` | `src/AffiliaterailCom/Models/WebhookEndpointList.cs` |
| `GetV1WebhookEndpointsError` | `src/AffiliaterailCom/Errors/GetV1WebhookEndpointsError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1WebhookEndpointsById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1WebhookEndpointsById(GetV1WebhookEndpointsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `WebhookEndpoint`
- **Result**: `Task<ApiResult<WebhookEndpoint, GetV1WebhookEndpointsByIdError>> GetV1WebhookEndpointsByIdAsResult(GetV1WebhookEndpointsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1WebhookEndpointsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1WebhookEndpointsByIdRequest` | `src/AffiliaterailCom/Requests/WebhookEndpoints/GetV1WebhookEndpointsByIdRequest.cs` |
| `WebhookEndpoint` | `src/AffiliaterailCom/Models/WebhookEndpoint.cs` |
| `GetV1WebhookEndpointsByIdError` | `src/AffiliaterailCom/Errors/GetV1WebhookEndpointsByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1WebhookEndpointsByIdDeliveries

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1WebhookEndpointsByIdDeliveries(GetV1WebhookEndpointsByIdDeliveriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `V1WebhookEndpointsDeliveriesResponse`
- **Result**: `Task<ApiResult<V1WebhookEndpointsDeliveriesResponse, GetV1WebhookEndpointsByIdDeliveriesError>> GetV1WebhookEndpointsByIdDeliveriesAsResult(GetV1WebhookEndpointsByIdDeliveriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1WebhookEndpointsByIdDeliveriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1WebhookEndpointsByIdDeliveriesRequest` | `src/AffiliaterailCom/Requests/WebhookEndpoints/GetV1WebhookEndpointsByIdDeliveriesRequest.cs` |
| `V1WebhookEndpointsDeliveriesResponse` | `src/AffiliaterailCom/Models/V1WebhookEndpointsDeliveriesResponse.cs` |
| `GetV1WebhookEndpointsByIdDeliveriesError` | `src/AffiliaterailCom/Errors/GetV1WebhookEndpointsByIdDeliveriesError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1WebhookEvents

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1WebhookEvents(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `V1WebhookEventsResponse`
- **Result**: `Task<ApiResult<V1WebhookEventsResponse, GetV1WebhookEventsError>> GetV1WebhookEventsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1WebhookEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `V1WebhookEventsResponse` | `src/AffiliaterailCom/Models/V1WebhookEventsResponse.cs` |
| `GetV1WebhookEventsError` | `src/AffiliaterailCom/Errors/GetV1WebhookEventsError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1WebhookDeliveriesByIdReplay

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1WebhookDeliveriesByIdReplay(PostV1WebhookDeliveriesByIdReplayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `V1WebhookDeliveriesReplayResponse`
- **Result**: `Task<ApiResult<V1WebhookDeliveriesReplayResponse, PostV1WebhookDeliveriesByIdReplayError>> PostV1WebhookDeliveriesByIdReplayAsResult(PostV1WebhookDeliveriesByIdReplayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1WebhookDeliveriesByIdReplayError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1WebhookDeliveriesByIdReplayRequest` | `src/AffiliaterailCom/Requests/WebhookEndpoints/PostV1WebhookDeliveriesByIdReplayRequest.cs` |
| `V1WebhookDeliveriesReplayResponse` | `src/AffiliaterailCom/Models/V1WebhookDeliveriesReplayResponse.cs` |
| `PostV1WebhookDeliveriesByIdReplayError` | `src/AffiliaterailCom/Errors/PostV1WebhookDeliveriesByIdReplayError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1WebhookEndpoints

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1WebhookEndpoints(PostV1WebhookEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `WebhookEndpoint`
- **Result**: `Task<ApiResult<WebhookEndpoint, PostV1WebhookEndpointsError>> PostV1WebhookEndpointsAsResult(PostV1WebhookEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1WebhookEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1WebhookEndpointsRequest` | `src/AffiliaterailCom/Requests/WebhookEndpoints/PostV1WebhookEndpointsRequest.cs` |
| `WebhookEndpointCreate` | `src/AffiliaterailCom/Models/WebhookEndpointCreate.cs` |
| `WebhookEndpoint` | `src/AffiliaterailCom/Models/WebhookEndpoint.cs` |
| `PostV1WebhookEndpointsError` | `src/AffiliaterailCom/Errors/PostV1WebhookEndpointsError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1WebhookEndpointsById

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1WebhookEndpointsById(PostV1WebhookEndpointsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `WebhookEndpoint`
- **Result**: `Task<ApiResult<WebhookEndpoint, PostV1WebhookEndpointsByIdError>> PostV1WebhookEndpointsByIdAsResult(PostV1WebhookEndpointsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1WebhookEndpointsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1WebhookEndpointsByIdRequest` | `src/AffiliaterailCom/Requests/WebhookEndpoints/PostV1WebhookEndpointsByIdRequest.cs` |
| `WebhookEndpointUpdate` | `src/AffiliaterailCom/Models/WebhookEndpointUpdate.cs` |
| `WebhookEndpoint` | `src/AffiliaterailCom/Models/WebhookEndpoint.cs` |
| `PostV1WebhookEndpointsByIdError` | `src/AffiliaterailCom/Errors/PostV1WebhookEndpointsByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1WebhookEndpointsByIdPing

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1WebhookEndpointsByIdPing(PostV1WebhookEndpointsByIdPingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `V1WebhookEndpointsPingResponse`
- **Result**: `Task<ApiResult<V1WebhookEndpointsPingResponse, PostV1WebhookEndpointsByIdPingError>> PostV1WebhookEndpointsByIdPingAsResult(PostV1WebhookEndpointsByIdPingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1WebhookEndpointsByIdPingError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1WebhookEndpointsByIdPingRequest` | `src/AffiliaterailCom/Requests/WebhookEndpoints/PostV1WebhookEndpointsByIdPingRequest.cs` |
| `V1WebhookEndpointsPingRequest` | `src/AffiliaterailCom/Models/V1WebhookEndpointsPingRequest.cs` |
| `V1WebhookEndpointsPingResponse` | `src/AffiliaterailCom/Models/V1WebhookEndpointsPingResponse.cs` |
| `PostV1WebhookEndpointsByIdPingError` | `src/AffiliaterailCom/Errors/PostV1WebhookEndpointsByIdPingError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1WebhookEndpointsByIdRotateSecret

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1WebhookEndpointsByIdRotateSecret(PostV1WebhookEndpointsByIdRotateSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `WebhookEndpoint`
- **Result**: `Task<ApiResult<WebhookEndpoint, PostV1WebhookEndpointsByIdRotateSecretError>> PostV1WebhookEndpointsByIdRotateSecretAsResult(PostV1WebhookEndpointsByIdRotateSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1WebhookEndpointsByIdRotateSecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1WebhookEndpointsByIdRotateSecretRequest` | `src/AffiliaterailCom/Requests/WebhookEndpoints/PostV1WebhookEndpointsByIdRotateSecretRequest.cs` |
| `WebhookEndpoint` | `src/AffiliaterailCom/Models/WebhookEndpoint.cs` |
| `PostV1WebhookEndpointsByIdRotateSecretError` | `src/AffiliaterailCom/Errors/PostV1WebhookEndpointsByIdRotateSecretError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

