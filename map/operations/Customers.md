<!-- Generated file — do not edit; regenerated with the SDK. -->

# Customers — operations

Accessor: `client.Customers` · Source: `src/AffiliaterailCom/Api/Customers.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteV1CustomersById

- **Auth**: `options.BearerAuth`
- **Signature**: `DeleteV1CustomersById(DeleteV1CustomersByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Deleted`
- **Result**: `Task<ApiResult<Deleted, DeleteV1CustomersByIdError>> DeleteV1CustomersByIdAsResult(DeleteV1CustomersByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteV1CustomersByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteV1CustomersByIdRequest` | `src/AffiliaterailCom/Requests/Customers/DeleteV1CustomersByIdRequest.cs` |
| `Deleted` | `src/AffiliaterailCom/Models/Deleted.cs` |
| `DeleteV1CustomersByIdError` | `src/AffiliaterailCom/Errors/DeleteV1CustomersByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1Customers

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1Customers(GetV1CustomersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProgramId`
- **Query params (wire ← C#)**: `program_id` ← `ProgramId`, `limit` ← `Limit`, `starting_after` ← `StartingAfter`, `ending_before` ← `EndingBefore`, `expand[]` ← `Expand`, `include[]` ← `Include`, `partner_id` ← `PartnerId`, `status` ← `Status`, `email` ← `Email`, `external_customer_id` ← `ExternalCustomerId`
- **Returns**: `CustomerList`
- **Result**: `Task<ApiResult<CustomerList, GetV1CustomersError>> GetV1CustomersAsResult(GetV1CustomersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1CustomersError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1CustomersRequest` | `src/AffiliaterailCom/Requests/Customers/GetV1CustomersRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `StatusRefunded` | `src/AffiliaterailCom/Models/Enums/StatusRefunded.cs` |
| `CustomerList` | `src/AffiliaterailCom/Models/CustomerList.cs` |
| `GetV1CustomersError` | `src/AffiliaterailCom/Errors/GetV1CustomersError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### GetV1CustomersById

- **Auth**: `options.BearerAuth`
- **Signature**: `GetV1CustomersById(GetV1CustomersByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `expand[]` ← `Expand`, `include[]` ← `Include`
- **Returns**: `Customer`
- **Result**: `Task<ApiResult<Customer, GetV1CustomersByIdError>> GetV1CustomersByIdAsResult(GetV1CustomersByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetV1CustomersByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetV1CustomersByIdRequest` | `src/AffiliaterailCom/Requests/Customers/GetV1CustomersByIdRequest.cs` |
| `Expand` | `src/AffiliaterailCom/Models/AnyOf/Expand.cs` |
| `Include` | `src/AffiliaterailCom/Models/AnyOf/Include.cs` |
| `Customer` | `src/AffiliaterailCom/Models/Customer.cs` |
| `GetV1CustomersByIdError` | `src/AffiliaterailCom/Errors/GetV1CustomersByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1Customers

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1Customers(PostV1CustomersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Customer`
- **Result**: `Task<ApiResult<Customer, PostV1CustomersError>> PostV1CustomersAsResult(PostV1CustomersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1CustomersError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1CustomersRequest` | `src/AffiliaterailCom/Requests/Customers/PostV1CustomersRequest.cs` |
| `CustomerCreate` | `src/AffiliaterailCom/Models/CustomerCreate.cs` |
| `Customer` | `src/AffiliaterailCom/Models/Customer.cs` |
| `PostV1CustomersError` | `src/AffiliaterailCom/Errors/PostV1CustomersError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

### PostV1CustomersById

- **Auth**: `options.BearerAuth`
- **Signature**: `PostV1CustomersById(PostV1CustomersByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `Body`
- **Returns**: `Customer`
- **Result**: `Task<ApiResult<Customer, PostV1CustomersByIdError>> PostV1CustomersByIdAsResult(PostV1CustomersByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PostV1CustomersByIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 404, 422, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostV1CustomersByIdRequest` | `src/AffiliaterailCom/Requests/Customers/PostV1CustomersByIdRequest.cs` |
| `CustomerUpdate` | `src/AffiliaterailCom/Models/CustomerUpdate.cs` |
| `Customer` | `src/AffiliaterailCom/Models/Customer.cs` |
| `PostV1CustomersByIdError` | `src/AffiliaterailCom/Errors/PostV1CustomersByIdError.cs` |
| `Error` | `src/AffiliaterailCom/Models/Error.cs` |

