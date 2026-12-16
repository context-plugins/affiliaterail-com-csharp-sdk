<!-- Generated file — do not edit; regenerated with the SDK. -->

# Messaging — operations

Accessor: `client.Messaging` · Source: `src/AffiliaterailCom/Api/Messaging.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetV1Campaigns

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1Campaigns(GetV1CampaignsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProgramId`
- **Query params (wire ← C#)**: `program_id` ← `ProgramId`
- **Returns**: `CampaignList`
- **Result**: `Task<ApiResult<CampaignList, GetV1CampaignsError>> GetV1CampaignsAsResult(GetV1CampaignsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1CampaignsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1CampaignsRequest` | `src/AffiliaterailCom/Requests/Messaging/GetV1CampaignsRequest.cs` |
| `CampaignList` | `src/AffiliaterailCom/Models/CampaignList.cs` |
| `GetV1CampaignsError` | `src/AffiliaterailCom/Errors/GetV1CampaignsError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1CampaignsById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1CampaignsById(GetV1CampaignsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `ProgramId`
- **Query params (wire ← C#)**: `program_id` ← `ProgramId`
- **Returns**: `Campaign`
- **Result**: `Task<ApiResult<Campaign, GetV1CampaignsByIdError>> GetV1CampaignsByIdAsResult(GetV1CampaignsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1CampaignsByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1CampaignsByIdRequest` | `src/AffiliaterailCom/Requests/Messaging/GetV1CampaignsByIdRequest.cs` |
| `Campaign` | `src/AffiliaterailCom/Models/Campaign.cs` |
| `GetV1CampaignsByIdError` | `src/AffiliaterailCom/Errors/GetV1CampaignsByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1Sequences

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1Sequences(GetV1SequencesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProgramId`
- **Query params (wire ← C#)**: `program_id` ← `ProgramId`
- **Returns**: `SequenceList`
- **Result**: `Task<ApiResult<SequenceList, GetV1SequencesError>> GetV1SequencesAsResult(GetV1SequencesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1SequencesError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1SequencesRequest` | `src/AffiliaterailCom/Requests/Messaging/GetV1SequencesRequest.cs` |
| `SequenceList` | `src/AffiliaterailCom/Models/SequenceList.cs` |
| `GetV1SequencesError` | `src/AffiliaterailCom/Errors/GetV1SequencesError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1CampaignsByIdSend

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1CampaignsByIdSend(PostV1CampaignsByIdSendRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `Campaign`
- **Result**: `Task<ApiResult<Campaign, PostV1CampaignsByIdSendError>> PostV1CampaignsByIdSendAsResult(PostV1CampaignsByIdSendRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1CampaignsByIdSendError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1CampaignsByIdSendRequest` | `src/AffiliaterailCom/Requests/Messaging/PostV1CampaignsByIdSendRequest.cs` |
| `CampaignSend` | `src/AffiliaterailCom/Models/CampaignSend.cs` |
| `Campaign` | `src/AffiliaterailCom/Models/Campaign.cs` |
| `PostV1CampaignsByIdSendError` | `src/AffiliaterailCom/Errors/PostV1CampaignsByIdSendError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1SequencesByIdPause

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1SequencesByIdPause(PostV1SequencesByIdPauseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `Sequence`
- **Result**: `Task<ApiResult<Sequence, PostV1SequencesByIdPauseError>> PostV1SequencesByIdPauseAsResult(PostV1SequencesByIdPauseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1SequencesByIdPauseError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1SequencesByIdPauseRequest` | `src/AffiliaterailCom/Requests/Messaging/PostV1SequencesByIdPauseRequest.cs` |
| `SequenceAction` | `src/AffiliaterailCom/Models/SequenceAction.cs` |
| `Sequence` | `src/AffiliaterailCom/Models/Sequence.cs` |
| `PostV1SequencesByIdPauseError` | `src/AffiliaterailCom/Errors/PostV1SequencesByIdPauseError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1SequencesByIdResume

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1SequencesByIdResume(PostV1SequencesByIdResumeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `Sequence`
- **Result**: `Task<ApiResult<Sequence, PostV1SequencesByIdResumeError>> PostV1SequencesByIdResumeAsResult(PostV1SequencesByIdResumeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1SequencesByIdResumeError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1SequencesByIdResumeRequest` | `src/AffiliaterailCom/Requests/Messaging/PostV1SequencesByIdResumeRequest.cs` |
| `SequenceResume` | `src/AffiliaterailCom/Models/SequenceResume.cs` |
| `Sequence` | `src/AffiliaterailCom/Models/Sequence.cs` |
| `PostV1SequencesByIdResumeError` | `src/AffiliaterailCom/Errors/PostV1SequencesByIdResumeError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

