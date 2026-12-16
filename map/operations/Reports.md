<!-- Generated file — do not edit; regenerated with the SDK. -->

# Reports — operations

Accessor: `client.Reports` · Source: `src/AffiliaterailCom/Api/Reports.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetV1Reports

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1Reports(GetV1ReportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProgramId`
- **Query params (wire ← C#)**: `program_id` ← `ProgramId`, `dimension` ← `Dimension`, `from` ← `From`, `to` ← `To`, `partner_id` ← `PartnerId`, `group_id` ← `GroupId`, `tag_id` ← `TagId`, `granularity` ← `Granularity`, `compare` ← `Compare`
- **Returns**: `Report`
- **Result**: `Task<ApiResult<Report, GetV1ReportsError>> GetV1ReportsAsResult(GetV1ReportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1ReportsError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1ReportsRequest` | `src/AffiliaterailCom/Requests/Reports/GetV1ReportsRequest.cs` |
| `Dimension` | `src/AffiliaterailCom/Models/Enums/Dimension.cs` |
| `Granularity` | `src/AffiliaterailCom/Models/Enums/Granularity.cs` |
| `Compare` | `src/AffiliaterailCom/Models/Enums/Compare.cs` |
| `Report` | `src/AffiliaterailCom/Models/Report.cs` |
| `GetV1ReportsError` | `src/AffiliaterailCom/Errors/GetV1ReportsError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

