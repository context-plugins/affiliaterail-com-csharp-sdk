<!-- Generated file — do not edit; regenerated with the SDK. -->

# ApiKeys — operations

Accessor: `client.ApiKeys` · Source: `src/AffiliaterailCom/Api/ApiKeys.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### PostV1InboundSigning

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1InboundSigning(PostV1InboundSigningRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `InboundSigning`
- **Result**: `Task<ApiResult<InboundSigning, PostV1InboundSigningError>> PostV1InboundSigningAsResult(PostV1InboundSigningRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1InboundSigningError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1InboundSigningRequest` | `src/AffiliaterailCom/Requests/ApiKeys/PostV1InboundSigningRequest.cs` |
| `InboundSigningUpdate` | `src/AffiliaterailCom/Models/InboundSigningUpdate.cs` |
| `InboundSigning` | `src/AffiliaterailCom/Models/InboundSigning.cs` |
| `PostV1InboundSigningError` | `src/AffiliaterailCom/Errors/PostV1InboundSigningError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

