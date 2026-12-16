# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AffiliaterailComClient](src/AffiliaterailCom/AffiliaterailComClient.cs)

## ApiKeys

> Source: [ApiKeys](src/AffiliaterailCom/Api/ApiKeys.cs)

<details>
<summary><code>Task&lt;InboundSigning&gt; PostV1InboundSigning(PostV1InboundSigningRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Applies to the key making the call. With `required: true`, every later request with this key must carry a valid `Rail-Signature` header: `t=,v1=` where the secret is the full API key string. Five-minute tolerance. `required: false` turns the requirement off; a signature sent voluntarily is always verified either way.

**Scope:** `write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ApiKeys.PostV1InboundSigning(new PostV1InboundSigningRequest
    {
        Body = new InboundSigningUpdate { Required = true },
    });
    // TODO: Handle 'response' of type InboundSigning
}
catch (ApiException<PostV1InboundSigningError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ApiKeys.PostV1InboundSigningAsResult(new PostV1InboundSigningRequest
{
    Body = new InboundSigningUpdate { Required = true },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type InboundSigning
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1InboundSigningRequest](src/AffiliaterailCom/Requests/ApiKeys/PostV1InboundSigningRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InboundSigning](src/AffiliaterailCom/Models/InboundSigning.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1InboundSigningError](src/AffiliaterailCom/Errors/PostV1InboundSigningError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;InboundSigning, PostV1InboundSigningError&gt;&gt; PostV1InboundSigningAsResult(PostV1InboundSigningRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Applications

> Source: [Applications](src/AffiliaterailCom/Api/Applications.cs)

<details>
<summary><code>Task&lt;ApplicationList&gt; GetV1Applications(GetV1ApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A real object with history: who applied, when, what they answered, who decided and why.

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.GetV1Applications(new GetV1ApplicationsRequest
    {
        ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type ApplicationList
}
catch (ApiException<GetV1ApplicationsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.GetV1ApplicationsAsResult(new GetV1ApplicationsRequest
{
    ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ApplicationList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1ApplicationsRequest](src/AffiliaterailCom/Requests/Applications/GetV1ApplicationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApplicationList](src/AffiliaterailCom/Models/ApplicationList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1ApplicationsError](src/AffiliaterailCom/Errors/GetV1ApplicationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ApplicationList, GetV1ApplicationsError&gt;&gt; GetV1ApplicationsAsResult(GetV1ApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Application&gt; GetV1ApplicationsById(GetV1ApplicationsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.GetV1ApplicationsById(new GetV1ApplicationsByIdRequest
    {
        Id = "app_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type Application
}
catch (ApiException<GetV1ApplicationsByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.GetV1ApplicationsByIdAsResult(new GetV1ApplicationsByIdRequest
{
    Id = "app_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Application
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1ApplicationsByIdRequest](src/AffiliaterailCom/Requests/Applications/GetV1ApplicationsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Application](src/AffiliaterailCom/Models/Application.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1ApplicationsByIdError](src/AffiliaterailCom/Errors/GetV1ApplicationsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Application, GetV1ApplicationsByIdError&gt;&gt; GetV1ApplicationsByIdAsResult(GetV1ApplicationsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Application&gt; PostV1ApplicationsByIdApprove(PostV1ApplicationsByIdApproveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The partner becomes active, the reviewer and time are recorded, `application.approved` and `affiliate.confirmed` fire, and the applicant gets the approval email with your overrides and sending domain. Refused when the application was already decided, or when your plan's revenue meter blocks new approvals.

**Scope:** `partners:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.PostV1ApplicationsByIdApprove(new PostV1ApplicationsByIdApproveRequest
    {
        Id = "app_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type Application
}
catch (ApiException<PostV1ApplicationsByIdApproveError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.PostV1ApplicationsByIdApproveAsResult(new PostV1ApplicationsByIdApproveRequest
{
    Id = "app_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Application
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1ApplicationsByIdApproveRequest](src/AffiliaterailCom/Requests/Applications/PostV1ApplicationsByIdApproveRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Application](src/AffiliaterailCom/Models/Application.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1ApplicationsByIdApproveError](src/AffiliaterailCom/Errors/PostV1ApplicationsByIdApproveError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Application, PostV1ApplicationsByIdApproveError&gt;&gt; PostV1ApplicationsByIdApproveAsResult(PostV1ApplicationsByIdApproveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Application&gt; PostV1ApplicationsByIdReject(PostV1ApplicationsByIdRejectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The partner is declined and told why: your `reason` reaches them word for word, and a blank one falls back to the program's default sentence. `application.rejected` fires.

**Scope:** `partners:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.PostV1ApplicationsByIdReject(new PostV1ApplicationsByIdRejectRequest
    {
        Id = "app_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type Application
}
catch (ApiException<PostV1ApplicationsByIdRejectError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.PostV1ApplicationsByIdRejectAsResult(new PostV1ApplicationsByIdRejectRequest
{
    Id = "app_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Application
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1ApplicationsByIdRejectRequest](src/AffiliaterailCom/Requests/Applications/PostV1ApplicationsByIdRejectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Application](src/AffiliaterailCom/Models/Application.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1ApplicationsByIdRejectError](src/AffiliaterailCom/Errors/PostV1ApplicationsByIdRejectError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Application, PostV1ApplicationsByIdRejectError&gt;&gt; PostV1ApplicationsByIdRejectAsResult(PostV1ApplicationsByIdRejectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Balances

> Source: [Balances](src/AffiliaterailCom/Api/Balances.cs)

<details>
<summary><code>Task&lt;BalanceList&gt; GetV1Balances(GetV1BalancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

One row per partner per currency: `pending_minor` (earned, inside the hold), `due_minor` (payable now), `paid_minor` (sent). Ordered by partner then currency; the cursor is a balance id.

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Balances.GetV1Balances(new GetV1BalancesRequest
    {
        ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type BalanceList
}
catch (ApiException<GetV1BalancesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Balances.GetV1BalancesAsResult(new GetV1BalancesRequest
{
    ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BalanceList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1BalancesRequest](src/AffiliaterailCom/Requests/Balances/GetV1BalancesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BalanceList](src/AffiliaterailCom/Models/BalanceList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1BalancesError](src/AffiliaterailCom/Errors/GetV1BalancesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BalanceList, GetV1BalancesError&gt;&gt; GetV1BalancesAsResult(GetV1BalancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Balance&gt; GetV1BalancesById(GetV1BalancesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Balances.GetV1BalancesById(new GetV1BalancesByIdRequest
    {
        Id = "bal_part_7uSyy9FqVLCFWrdPeZaK_USD",
    });
    // TODO: Handle 'response' of type Balance
}
catch (ApiException<GetV1BalancesByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Balances.GetV1BalancesByIdAsResult(new GetV1BalancesByIdRequest
{
    Id = "bal_part_7uSyy9FqVLCFWrdPeZaK_USD",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Balance
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1BalancesByIdRequest](src/AffiliaterailCom/Requests/Balances/GetV1BalancesByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Balance](src/AffiliaterailCom/Models/Balance.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1BalancesByIdError](src/AffiliaterailCom/Errors/GetV1BalancesByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Balance, GetV1BalancesByIdError&gt;&gt; GetV1BalancesByIdAsResult(GetV1BalancesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Clicks

> Source: [Clicks](src/AffiliaterailCom/Api/Clicks.cs)

<details>
<summary><code>Task&lt;ClickList&gt; GetV1Clicks(GetV1ClicksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clicks.GetV1Clicks(new GetV1ClicksRequest
    {
        ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type ClickList
}
catch (ApiException<GetV1ClicksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clicks.GetV1ClicksAsResult(new GetV1ClicksRequest
{
    ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ClickList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1ClicksRequest](src/AffiliaterailCom/Requests/Clicks/GetV1ClicksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ClickList](src/AffiliaterailCom/Models/ClickList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1ClicksError](src/AffiliaterailCom/Errors/GetV1ClicksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ClickList, GetV1ClicksError&gt;&gt; GetV1ClicksAsResult(GetV1ClicksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Click&gt; GetV1ClicksById(GetV1ClicksByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clicks.GetV1ClicksById(new GetV1ClicksByIdRequest { Id = "clk_7uSyy9FqVLCFWrdPeZaK" });
    // TODO: Handle 'response' of type Click
}
catch (ApiException<GetV1ClicksByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clicks.GetV1ClicksByIdAsResult(new GetV1ClicksByIdRequest
{
    Id = "clk_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Click
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1ClicksByIdRequest](src/AffiliaterailCom/Requests/Clicks/GetV1ClicksByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Click](src/AffiliaterailCom/Models/Click.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1ClicksByIdError](src/AffiliaterailCom/Errors/GetV1ClicksByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Click, GetV1ClicksByIdError&gt;&gt; GetV1ClicksByIdAsResult(GetV1ClicksByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Click&gt; PostV1Clicks(PostV1ClicksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Server-side tracking: the same resolution `rail.js` uses (handle first, then custom link values). An unknown value is a 404, not a silent drop. The same `visitor_token` across clicks joins one referral.

**Scope:** `commissions:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Clicks.PostV1Clicks(new PostV1ClicksRequest
    {
        Body = new ClickCreate
        {
            ProgramId = "some example string",
            Value = "some example string",
            LandingUrl = "https://example.com",
            VisitorToken = "some example string",
        },
    });
    // TODO: Handle 'response' of type Click
}
catch (ApiException<PostV1ClicksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clicks.PostV1ClicksAsResult(new PostV1ClicksRequest
{
    Body = new ClickCreate
    {
        ProgramId = "some example string",
        Value = "some example string",
        LandingUrl = "https://example.com",
        VisitorToken = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Click
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1ClicksRequest](src/AffiliaterailCom/Requests/Clicks/PostV1ClicksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Click](src/AffiliaterailCom/Models/Click.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1ClicksError](src/AffiliaterailCom/Errors/PostV1ClicksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Click, PostV1ClicksError&gt;&gt; PostV1ClicksAsResult(PostV1ClicksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CommissionRules

> Source: [CommissionRules](src/AffiliaterailCom/Api/CommissionRules.cs)

<details>
<summary><code>Task&lt;Deleted&gt; DeleteV1RulesById(DeleteV1RulesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Commissions it produced keep their `rule_id` for the audit trail.

**Scope:** `commissions:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CommissionRules.DeleteV1RulesById(new DeleteV1RulesByIdRequest
    {
        Id = "flw_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type Deleted
}
catch (ApiException<DeleteV1RulesByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CommissionRules.DeleteV1RulesByIdAsResult(new DeleteV1RulesByIdRequest
{
    Id = "flw_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Deleted
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteV1RulesByIdRequest](src/AffiliaterailCom/Requests/CommissionRules/DeleteV1RulesByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Deleted](src/AffiliaterailCom/Models/Deleted.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[DeleteV1RulesByIdError](src/AffiliaterailCom/Errors/DeleteV1RulesByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Deleted, DeleteV1RulesByIdError&gt;&gt; DeleteV1RulesByIdAsResult(DeleteV1RulesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RuleList&gt; GetV1Rules(GetV1RulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Ordered by `priority` then specificity (partner beats group beats program-wide). Each rule carries its ordered `branches`; the first matching branch wins, falling back to the rule's own rate.

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CommissionRules.GetV1Rules(new GetV1RulesRequest
    {
        ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type RuleList
}
catch (ApiException<GetV1RulesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CommissionRules.GetV1RulesAsResult(new GetV1RulesRequest
{
    ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RuleList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1RulesRequest](src/AffiliaterailCom/Requests/CommissionRules/GetV1RulesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RuleList](src/AffiliaterailCom/Models/RuleList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1RulesError](src/AffiliaterailCom/Errors/GetV1RulesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RuleList, GetV1RulesError&gt;&gt; GetV1RulesAsResult(GetV1RulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Rule&gt; GetV1RulesById(GetV1RulesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CommissionRules.GetV1RulesById(new GetV1RulesByIdRequest
    {
        Id = "flw_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type Rule
}
catch (ApiException<GetV1RulesByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CommissionRules.GetV1RulesByIdAsResult(new GetV1RulesByIdRequest
{
    Id = "flw_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Rule
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1RulesByIdRequest](src/AffiliaterailCom/Requests/CommissionRules/GetV1RulesByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Rule](src/AffiliaterailCom/Models/Rule.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1RulesByIdError](src/AffiliaterailCom/Errors/GetV1RulesByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Rule, GetV1RulesByIdError&gt;&gt; GetV1RulesByIdAsResult(GetV1RulesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RuleRevisionList&gt; GetV1RulesByIdRevisions(GetV1RulesByIdRevisionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Every version this rule has been in, newest first. A revision holds the rule as it stood BEFORE one edit, so the revisions plus the live rule are its whole history: `created_at` is the moment that version stopped being true, and the version before it ran until then. A rule nobody has edited has no revisions. Rate changes here are forward-only and are never grandfathered, so this is a record and not an undo.

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CommissionRules.GetV1RulesByIdRevisions(new GetV1RulesByIdRevisionsRequest
    {
        Id = "flw_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type RuleRevisionList
}
catch (ApiException<GetV1RulesByIdRevisionsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CommissionRules.GetV1RulesByIdRevisionsAsResult(new GetV1RulesByIdRevisionsRequest
{
    Id = "flw_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RuleRevisionList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1RulesByIdRevisionsRequest](src/AffiliaterailCom/Requests/CommissionRules/GetV1RulesByIdRevisionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RuleRevisionList](src/AffiliaterailCom/Models/RuleRevisionList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1RulesByIdRevisionsError](src/AffiliaterailCom/Errors/GetV1RulesByIdRevisionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RuleRevisionList, GetV1RulesByIdRevisionsError&gt;&gt; GetV1RulesByIdRevisionsAsResult(GetV1RulesByIdRevisionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Rule&gt; PostV1Rules(PostV1RulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Counts against the plan's commission-rule quota. Scope to a group or a partner, not both.

**Scope:** `commissions:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CommissionRules.PostV1Rules(new PostV1RulesRequest
    {
        Body = new RuleCreate { ProgramId = "some example string", Name = "some example string" },
    });
    // TODO: Handle 'response' of type Rule
}
catch (ApiException<PostV1RulesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CommissionRules.PostV1RulesAsResult(new PostV1RulesRequest
{
    Body = new RuleCreate { ProgramId = "some example string", Name = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Rule
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1RulesRequest](src/AffiliaterailCom/Requests/CommissionRules/PostV1RulesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Rule](src/AffiliaterailCom/Models/Rule.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1RulesError](src/AffiliaterailCom/Errors/PostV1RulesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Rule, PostV1RulesError&gt;&gt; PostV1RulesAsResult(PostV1RulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Rule&gt; PostV1RulesById(PostV1RulesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Send the whole rule. `branches` replaces the list: branches with an `id` are kept (and the commissions citing them keep pointing at them), the rest are created, omitted ones are deleted.

**Scope:** `commissions:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CommissionRules.PostV1RulesById(new PostV1RulesByIdRequest
    {
        Id = "flw_7uSyy9FqVLCFWrdPeZaK",
        Body = new RuleUpdate(),
    });
    // TODO: Handle 'response' of type Rule
}
catch (ApiException<PostV1RulesByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CommissionRules.PostV1RulesByIdAsResult(new PostV1RulesByIdRequest
{
    Id = "flw_7uSyy9FqVLCFWrdPeZaK",
    Body = new RuleUpdate(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Rule
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1RulesByIdRequest](src/AffiliaterailCom/Requests/CommissionRules/PostV1RulesByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Rule](src/AffiliaterailCom/Models/Rule.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1RulesByIdError](src/AffiliaterailCom/Errors/PostV1RulesByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Rule, PostV1RulesByIdError&gt;&gt; PostV1RulesByIdAsResult(PostV1RulesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Commissions

> Source: [Commissions](src/AffiliaterailCom/Api/Commissions.cs)

<details>
<summary><code>Task&lt;CommissionList&gt; GetV1Commissions(GetV1CommissionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Every commission says which rule and which branch produced it.

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Commissions.GetV1Commissions(new GetV1CommissionsRequest
    {
        ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type CommissionList
}
catch (ApiException<GetV1CommissionsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Commissions.GetV1CommissionsAsResult(new GetV1CommissionsRequest
{
    ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CommissionList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1CommissionsRequest](src/AffiliaterailCom/Requests/Commissions/GetV1CommissionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CommissionList](src/AffiliaterailCom/Models/CommissionList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1CommissionsError](src/AffiliaterailCom/Errors/GetV1CommissionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CommissionList, GetV1CommissionsError&gt;&gt; GetV1CommissionsAsResult(GetV1CommissionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Commission&gt; GetV1CommissionsById(GetV1CommissionsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Commissions.GetV1CommissionsById(new GetV1CommissionsByIdRequest
    {
        Id = "com_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type Commission
}
catch (ApiException<GetV1CommissionsByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Commissions.GetV1CommissionsByIdAsResult(new GetV1CommissionsByIdRequest
{
    Id = "com_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Commission
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1CommissionsByIdRequest](src/AffiliaterailCom/Requests/Commissions/GetV1CommissionsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Commission](src/AffiliaterailCom/Models/Commission.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1CommissionsByIdError](src/AffiliaterailCom/Errors/GetV1CommissionsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Commission, GetV1CommissionsByIdError&gt;&gt; GetV1CommissionsByIdAsResult(GetV1CommissionsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;MaturingCommissionList&gt; GetV1CommissionsMaturing(GetV1CommissionsMaturingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Commissions whose `mature_at` falls inside the inclusive range, oldest first, straight off the maturity index. This answers the most common partner question, when am I paid: `approved` commissions become payable at `mature_at`; `pending` ones still need approval first, so filter by `status` when you only want the certain money. Amounts are integer minor units with their currency, as everywhere.

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Commissions.GetV1CommissionsMaturing(new GetV1CommissionsMaturingRequest
    {
        ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
        From = "some example string",
        To = "some example string",
        Limit = "25",
    });
    // TODO: Handle 'response' of type MaturingCommissionList
}
catch (ApiException<GetV1CommissionsMaturingError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Commissions.GetV1CommissionsMaturingAsResult(new GetV1CommissionsMaturingRequest
{
    ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
    From = "some example string",
    To = "some example string",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type MaturingCommissionList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1CommissionsMaturingRequest](src/AffiliaterailCom/Requests/Commissions/GetV1CommissionsMaturingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MaturingCommissionList](src/AffiliaterailCom/Models/MaturingCommissionList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1CommissionsMaturingError](src/AffiliaterailCom/Errors/GetV1CommissionsMaturingError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;MaturingCommissionList, GetV1CommissionsMaturingError&gt;&gt; GetV1CommissionsMaturingAsResult(GetV1CommissionsMaturingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Commission&gt; PostV1Commissions(PostV1CommissionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A commission the engine did not produce: a bonus, or a missed referral attached to a sale. Approved on creation, held for the program's holding period, audited with your reason.

**Scope:** `commissions:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Commissions.PostV1Commissions(new PostV1CommissionsRequest
    {
        Body = new CommissionCreate
        {
            ProgramId = "some example string",
            PartnerId = "some example string",
            AmountMinor = 1,
            Reason = "some example string",
        },
    });
    // TODO: Handle 'response' of type Commission
}
catch (ApiException<PostV1CommissionsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Commissions.PostV1CommissionsAsResult(new PostV1CommissionsRequest
{
    Body = new CommissionCreate
    {
        ProgramId = "some example string",
        PartnerId = "some example string",
        AmountMinor = 1,
        Reason = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Commission
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1CommissionsRequest](src/AffiliaterailCom/Requests/Commissions/PostV1CommissionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Commission](src/AffiliaterailCom/Models/Commission.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1CommissionsError](src/AffiliaterailCom/Errors/PostV1CommissionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Commission, PostV1CommissionsError&gt;&gt; PostV1CommissionsAsResult(PostV1CommissionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Commission&gt; PostV1CommissionsByIdApprove(PostV1CommissionsByIdApproveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

`pending` -> `approved`, or straight to `due` when the holding period has already run. Anything else is refused with the reason.

**Scope:** `commissions:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Commissions.PostV1CommissionsByIdApprove(new PostV1CommissionsByIdApproveRequest
    {
        Id = "com_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type Commission
}
catch (ApiException<PostV1CommissionsByIdApproveError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Commissions.PostV1CommissionsByIdApproveAsResult(new PostV1CommissionsByIdApproveRequest
{
    Id = "com_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Commission
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1CommissionsByIdApproveRequest](src/AffiliaterailCom/Requests/Commissions/PostV1CommissionsByIdApproveRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Commission](src/AffiliaterailCom/Models/Commission.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1CommissionsByIdApproveError](src/AffiliaterailCom/Errors/PostV1CommissionsByIdApproveError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Commission, PostV1CommissionsByIdApproveError&gt;&gt; PostV1CommissionsByIdApproveAsResult(PostV1CommissionsByIdApproveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Commission&gt; PostV1CommissionsByIdReject(PostV1CommissionsByIdRejectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Unpaid only. The reason is required and lands in the audit log and the partner's view.

**Scope:** `commissions:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Commissions.PostV1CommissionsByIdReject(new PostV1CommissionsByIdRejectRequest
    {
        Id = "com_7uSyy9FqVLCFWrdPeZaK",
        Body = new CommissionReject { Reason = "some example string" },
    });
    // TODO: Handle 'response' of type Commission
}
catch (ApiException<PostV1CommissionsByIdRejectError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Commissions.PostV1CommissionsByIdRejectAsResult(new PostV1CommissionsByIdRejectRequest
{
    Id = "com_7uSyy9FqVLCFWrdPeZaK",
    Body = new CommissionReject { Reason = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Commission
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1CommissionsByIdRejectRequest](src/AffiliaterailCom/Requests/Commissions/PostV1CommissionsByIdRejectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Commission](src/AffiliaterailCom/Models/Commission.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1CommissionsByIdRejectError](src/AffiliaterailCom/Errors/PostV1CommissionsByIdRejectError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Commission, PostV1CommissionsByIdRejectError&gt;&gt; PostV1CommissionsByIdRejectAsResult(PostV1CommissionsByIdRejectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Coupons

> Source: [Coupons](src/AffiliaterailCom/Api/Coupons.cs)

<details>
<summary><code>Task&lt;Deleted&gt; DeleteV1CouponsById(DeleteV1CouponsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `partners:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Coupons.DeleteV1CouponsById(new DeleteV1CouponsByIdRequest
    {
        Id = "cpn_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type Deleted
}
catch (ApiException<DeleteV1CouponsByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Coupons.DeleteV1CouponsByIdAsResult(new DeleteV1CouponsByIdRequest
{
    Id = "cpn_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Deleted
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteV1CouponsByIdRequest](src/AffiliaterailCom/Requests/Coupons/DeleteV1CouponsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Deleted](src/AffiliaterailCom/Models/Deleted.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[DeleteV1CouponsByIdError](src/AffiliaterailCom/Errors/DeleteV1CouponsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Deleted, DeleteV1CouponsByIdError&gt;&gt; DeleteV1CouponsByIdAsResult(DeleteV1CouponsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CouponList&gt; GetV1Coupons(GetV1CouponsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Coupon codes are created by you in your payment processor and registered here so a checkout that used one is attributed to the partner.

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Coupons.GetV1Coupons(new GetV1CouponsRequest
    {
        ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type CouponList
}
catch (ApiException<GetV1CouponsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Coupons.GetV1CouponsAsResult(new GetV1CouponsRequest
{
    ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CouponList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1CouponsRequest](src/AffiliaterailCom/Requests/Coupons/GetV1CouponsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CouponList](src/AffiliaterailCom/Models/CouponList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1CouponsError](src/AffiliaterailCom/Errors/GetV1CouponsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CouponList, GetV1CouponsError&gt;&gt; GetV1CouponsAsResult(GetV1CouponsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Coupon&gt; GetV1CouponsById(GetV1CouponsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Coupons.GetV1CouponsById(new GetV1CouponsByIdRequest
    {
        Id = "cpn_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type Coupon
}
catch (ApiException<GetV1CouponsByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Coupons.GetV1CouponsByIdAsResult(new GetV1CouponsByIdRequest
{
    Id = "cpn_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Coupon
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1CouponsByIdRequest](src/AffiliaterailCom/Requests/Coupons/GetV1CouponsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Coupon](src/AffiliaterailCom/Models/Coupon.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1CouponsByIdError](src/AffiliaterailCom/Errors/GetV1CouponsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Coupon, GetV1CouponsByIdError&gt;&gt; GetV1CouponsByIdAsResult(GetV1CouponsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Coupon&gt; PostV1Coupons(PostV1CouponsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `partners:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Coupons.PostV1Coupons(new PostV1CouponsRequest
    {
        Body = new CouponCreate { ProgramId = "some example string", Code = "some example string" },
    });
    // TODO: Handle 'response' of type Coupon
}
catch (ApiException<PostV1CouponsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Coupons.PostV1CouponsAsResult(new PostV1CouponsRequest
{
    Body = new CouponCreate { ProgramId = "some example string", Code = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Coupon
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1CouponsRequest](src/AffiliaterailCom/Requests/Coupons/PostV1CouponsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Coupon](src/AffiliaterailCom/Models/Coupon.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1CouponsError](src/AffiliaterailCom/Errors/PostV1CouponsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Coupon, PostV1CouponsError&gt;&gt; PostV1CouponsAsResult(PostV1CouponsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Coupon&gt; PostV1CouponsById(PostV1CouponsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `partners:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Coupons.PostV1CouponsById(new PostV1CouponsByIdRequest
    {
        Id = "cpn_7uSyy9FqVLCFWrdPeZaK",
        Body = new CouponUpdate(),
    });
    // TODO: Handle 'response' of type Coupon
}
catch (ApiException<PostV1CouponsByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Coupons.PostV1CouponsByIdAsResult(new PostV1CouponsByIdRequest
{
    Id = "cpn_7uSyy9FqVLCFWrdPeZaK",
    Body = new CouponUpdate(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Coupon
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1CouponsByIdRequest](src/AffiliaterailCom/Requests/Coupons/PostV1CouponsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Coupon](src/AffiliaterailCom/Models/Coupon.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1CouponsByIdError](src/AffiliaterailCom/Errors/PostV1CouponsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Coupon, PostV1CouponsByIdError&gt;&gt; PostV1CouponsByIdAsResult(PostV1CouponsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Customers

> Source: [Customers](src/AffiliaterailCom/Api/Customers.cs)

<details>
<summary><code>Task&lt;Deleted&gt; DeleteV1CustomersById(DeleteV1CustomersByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Refused once the customer has sales: money that moved stays on the ledger.

**Scope:** `commissions:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Customers.DeleteV1CustomersById(new DeleteV1CustomersByIdRequest
    {
        Id = "cus_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type Deleted
}
catch (ApiException<DeleteV1CustomersByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Customers.DeleteV1CustomersByIdAsResult(new DeleteV1CustomersByIdRequest
{
    Id = "cus_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Deleted
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteV1CustomersByIdRequest](src/AffiliaterailCom/Requests/Customers/DeleteV1CustomersByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Deleted](src/AffiliaterailCom/Models/Deleted.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[DeleteV1CustomersByIdError](src/AffiliaterailCom/Errors/DeleteV1CustomersByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Deleted, DeleteV1CustomersByIdError&gt;&gt; DeleteV1CustomersByIdAsResult(DeleteV1CustomersByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CustomerList&gt; GetV1Customers(GetV1CustomersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Six explicit statuses, `refunded` included. The envelope is the same flat `{ data, has_more, total_count }` as every other list.

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Customers.GetV1Customers(new GetV1CustomersRequest
    {
        ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type CustomerList
}
catch (ApiException<GetV1CustomersError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Customers.GetV1CustomersAsResult(new GetV1CustomersRequest
{
    ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CustomerList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1CustomersRequest](src/AffiliaterailCom/Requests/Customers/GetV1CustomersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CustomerList](src/AffiliaterailCom/Models/CustomerList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1CustomersError](src/AffiliaterailCom/Errors/GetV1CustomersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CustomerList, GetV1CustomersError&gt;&gt; GetV1CustomersAsResult(GetV1CustomersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Customer&gt; GetV1CustomersById(GetV1CustomersByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Customers.GetV1CustomersById(new GetV1CustomersByIdRequest
    {
        Id = "cus_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type Customer
}
catch (ApiException<GetV1CustomersByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Customers.GetV1CustomersByIdAsResult(new GetV1CustomersByIdRequest
{
    Id = "cus_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Customer
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1CustomersByIdRequest](src/AffiliaterailCom/Requests/Customers/GetV1CustomersByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Customer](src/AffiliaterailCom/Models/Customer.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1CustomersByIdError](src/AffiliaterailCom/Errors/GetV1CustomersByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Customer, GetV1CustomersByIdError&gt;&gt; GetV1CustomersByIdAsResult(GetV1CustomersByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Customer&gt; PostV1Customers(PostV1CustomersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Through a click (`click_id`, the referral's identity carries over and the partner is whoever owns it) or directly to a partner (`partner_id`, recorded as `tracked_by: api`). Set `external_customer_id` so charges you send later match.

**Scope:** `commissions:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Customers.PostV1Customers(new PostV1CustomersRequest
    {
        Body = new CustomerCreate { ProgramId = "some example string" },
    });
    // TODO: Handle 'response' of type Customer
}
catch (ApiException<PostV1CustomersError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Customers.PostV1CustomersAsResult(new PostV1CustomersRequest
{
    Body = new CustomerCreate { ProgramId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Customer
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1CustomersRequest](src/AffiliaterailCom/Requests/Customers/PostV1CustomersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Customer](src/AffiliaterailCom/Models/Customer.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1CustomersError](src/AffiliaterailCom/Errors/PostV1CustomersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Customer, PostV1CustomersError&gt;&gt; PostV1CustomersAsResult(PostV1CustomersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Customer&gt; PostV1CustomersById(PostV1CustomersByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

`partner_id` reassigns the customer; the change is recorded as manual attribution and shown to both partners.

**Scope:** `commissions:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Customers.PostV1CustomersById(new PostV1CustomersByIdRequest
    {
        Id = "cus_7uSyy9FqVLCFWrdPeZaK",
        Body = new CustomerUpdate(),
    });
    // TODO: Handle 'response' of type Customer
}
catch (ApiException<PostV1CustomersByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Customers.PostV1CustomersByIdAsResult(new PostV1CustomersByIdRequest
{
    Id = "cus_7uSyy9FqVLCFWrdPeZaK",
    Body = new CustomerUpdate(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Customer
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1CustomersByIdRequest](src/AffiliaterailCom/Requests/Customers/PostV1CustomersByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Customer](src/AffiliaterailCom/Models/Customer.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1CustomersByIdError](src/AffiliaterailCom/Errors/PostV1CustomersByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Customer, PostV1CustomersByIdError&gt;&gt; PostV1CustomersByIdAsResult(PostV1CustomersByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Groups

> Source: [Groups](src/AffiliaterailCom/Api/Groups.cs)

<details>
<summary><code>Task&lt;Deleted&gt; DeleteV1GroupsById(DeleteV1GroupsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Partners in it are left without a group; commission rules scoped to it are deleted with it. The default group cannot be deleted.

**Scope:** `partners:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.DeleteV1GroupsById(new DeleteV1GroupsByIdRequest
    {
        Id = "grp_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type Deleted
}
catch (ApiException<DeleteV1GroupsByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Groups.DeleteV1GroupsByIdAsResult(new DeleteV1GroupsByIdRequest
{
    Id = "grp_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Deleted
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteV1GroupsByIdRequest](src/AffiliaterailCom/Requests/Groups/DeleteV1GroupsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Deleted](src/AffiliaterailCom/Models/Deleted.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[DeleteV1GroupsByIdError](src/AffiliaterailCom/Errors/DeleteV1GroupsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Deleted, DeleteV1GroupsByIdError&gt;&gt; DeleteV1GroupsByIdAsResult(DeleteV1GroupsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GroupList&gt; GetV1Groups(GetV1GroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A group is the commission and approval axis: commission rules scope to it. Presentation and tags are separate, so one group never has to carry seven concerns.

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GetV1Groups(new GetV1GroupsRequest
    {
        ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type GroupList
}
catch (ApiException<GetV1GroupsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Groups.GetV1GroupsAsResult(new GetV1GroupsRequest
{
    ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GroupList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1GroupsRequest](src/AffiliaterailCom/Requests/Groups/GetV1GroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GroupList](src/AffiliaterailCom/Models/GroupList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1GroupsError](src/AffiliaterailCom/Errors/GetV1GroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GroupList, GetV1GroupsError&gt;&gt; GetV1GroupsAsResult(GetV1GroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Group&gt; GetV1GroupsById(GetV1GroupsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GetV1GroupsById(new GetV1GroupsByIdRequest { Id = "grp_7uSyy9FqVLCFWrdPeZaK" });
    // TODO: Handle 'response' of type Group
}
catch (ApiException<GetV1GroupsByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Groups.GetV1GroupsByIdAsResult(new GetV1GroupsByIdRequest
{
    Id = "grp_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Group
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1GroupsByIdRequest](src/AffiliaterailCom/Requests/Groups/GetV1GroupsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Group](src/AffiliaterailCom/Models/Group.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1GroupsByIdError](src/AffiliaterailCom/Errors/GetV1GroupsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Group, GetV1GroupsByIdError&gt;&gt; GetV1GroupsByIdAsResult(GetV1GroupsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Group&gt; PostV1Groups(PostV1GroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `partners:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.PostV1Groups(new PostV1GroupsRequest
    {
        Body = new GroupCreate { ProgramId = "some example string", Name = "some example string" },
    });
    // TODO: Handle 'response' of type Group
}
catch (ApiException<PostV1GroupsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Groups.PostV1GroupsAsResult(new PostV1GroupsRequest
{
    Body = new GroupCreate { ProgramId = "some example string", Name = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Group
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1GroupsRequest](src/AffiliaterailCom/Requests/Groups/PostV1GroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Group](src/AffiliaterailCom/Models/Group.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1GroupsError](src/AffiliaterailCom/Errors/PostV1GroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Group, PostV1GroupsError&gt;&gt; PostV1GroupsAsResult(PostV1GroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Group&gt; PostV1GroupsById(PostV1GroupsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

`is_default: true` makes this the group new partners land in and clears the flag on the previous default.

**Scope:** `partners:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.PostV1GroupsById(new PostV1GroupsByIdRequest
    {
        Id = "grp_7uSyy9FqVLCFWrdPeZaK",
        Body = new GroupUpdate(),
    });
    // TODO: Handle 'response' of type Group
}
catch (ApiException<PostV1GroupsByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Groups.PostV1GroupsByIdAsResult(new PostV1GroupsByIdRequest
{
    Id = "grp_7uSyy9FqVLCFWrdPeZaK",
    Body = new GroupUpdate(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Group
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1GroupsByIdRequest](src/AffiliaterailCom/Requests/Groups/PostV1GroupsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Group](src/AffiliaterailCom/Models/Group.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1GroupsByIdError](src/AffiliaterailCom/Errors/PostV1GroupsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Group, PostV1GroupsByIdError&gt;&gt; PostV1GroupsByIdAsResult(PostV1GroupsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Links

> Source: [Links](src/AffiliaterailCom/Api/Links.cs)

<details>
<summary><code>Task&lt;Deleted&gt; DeleteV1LinksById(DeleteV1LinksByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The link stops being listed and cannot be retrieved again. The URL itself keeps redirecting for anyone still holding it, and its click history stays grouped under it, because deleting a link a partner has already published would break a promise they made to their own audience.

**Scope:** `partners:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Links.DeleteV1LinksById(new DeleteV1LinksByIdRequest
    {
        Id = "lnk_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type Deleted
}
catch (ApiException<DeleteV1LinksByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Links.DeleteV1LinksByIdAsResult(new DeleteV1LinksByIdRequest
{
    Id = "lnk_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Deleted
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteV1LinksByIdRequest](src/AffiliaterailCom/Requests/Links/DeleteV1LinksByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Deleted](src/AffiliaterailCom/Models/Deleted.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[DeleteV1LinksByIdError](src/AffiliaterailCom/Errors/DeleteV1LinksByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Deleted, DeleteV1LinksByIdError&gt;&gt; DeleteV1LinksByIdAsResult(DeleteV1LinksByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;LinkList&gt; GetV1Links(GetV1LinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Links.GetV1Links(new GetV1LinksRequest
    {
        ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type LinkList
}
catch (ApiException<GetV1LinksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Links.GetV1LinksAsResult(new GetV1LinksRequest
{
    ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type LinkList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1LinksRequest](src/AffiliaterailCom/Requests/Links/GetV1LinksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[LinkList](src/AffiliaterailCom/Models/LinkList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1LinksError](src/AffiliaterailCom/Errors/GetV1LinksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;LinkList, GetV1LinksError&gt;&gt; GetV1LinksAsResult(GetV1LinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Link&gt; GetV1LinksById(GetV1LinksByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Links.GetV1LinksById(new GetV1LinksByIdRequest { Id = "lnk_7uSyy9FqVLCFWrdPeZaK" });
    // TODO: Handle 'response' of type Link
}
catch (ApiException<GetV1LinksByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Links.GetV1LinksByIdAsResult(new GetV1LinksByIdRequest { Id = "lnk_7uSyy9FqVLCFWrdPeZaK" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Link
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1LinksByIdRequest](src/AffiliaterailCom/Requests/Links/GetV1LinksByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Link](src/AffiliaterailCom/Models/Link.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1LinksByIdError](src/AffiliaterailCom/Errors/GetV1LinksByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Link, GetV1LinksByIdError&gt;&gt; GetV1LinksByIdAsResult(GetV1LinksByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Link&gt; PostV1Links(PostV1LinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A destination plus a tracking value. The value defaults to the partner's handle; a custom value must be unique in the program.

**Scope:** `partners:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Links.PostV1Links(new PostV1LinksRequest
    {
        Body = new LinkCreate
        {
            ProgramId = "some example string",
            PartnerId = "some example string",
            DestinationUrl = "https://example.com",
        },
    });
    // TODO: Handle 'response' of type Link
}
catch (ApiException<PostV1LinksError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Links.PostV1LinksAsResult(new PostV1LinksRequest
{
    Body = new LinkCreate
    {
        ProgramId = "some example string",
        PartnerId = "some example string",
        DestinationUrl = "https://example.com",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Link
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1LinksRequest](src/AffiliaterailCom/Requests/Links/PostV1LinksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Link](src/AffiliaterailCom/Models/Link.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1LinksError](src/AffiliaterailCom/Errors/PostV1LinksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Link, PostV1LinksError&gt;&gt; PostV1LinksAsResult(PostV1LinksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Link&gt; PostV1LinksById(PostV1LinksByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Changing the destination never rewrites the tracking value: published links keep working.

**Scope:** `partners:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Links.PostV1LinksById(new PostV1LinksByIdRequest
    {
        Id = "lnk_7uSyy9FqVLCFWrdPeZaK",
        Body = new LinkUpdate(),
    });
    // TODO: Handle 'response' of type Link
}
catch (ApiException<PostV1LinksByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Links.PostV1LinksByIdAsResult(new PostV1LinksByIdRequest
{
    Id = "lnk_7uSyy9FqVLCFWrdPeZaK",
    Body = new LinkUpdate(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Link
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1LinksByIdRequest](src/AffiliaterailCom/Requests/Links/PostV1LinksByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Link](src/AffiliaterailCom/Models/Link.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1LinksByIdError](src/AffiliaterailCom/Errors/PostV1LinksByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Link, PostV1LinksByIdError&gt;&gt; PostV1LinksByIdAsResult(PostV1LinksByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Messaging

> Source: [Messaging](src/AffiliaterailCom/Api/Messaging.cs)

<details>
<summary><code>Task&lt;CampaignList&gt; GetV1Campaigns(GetV1CampaignsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Newest first, with delivery stats. Drafts are composed in the dashboard.

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Messaging.GetV1Campaigns(new GetV1CampaignsRequest
    {
        ProgramId = "some example string",
    });
    // TODO: Handle 'response' of type CampaignList
}
catch (ApiException<GetV1CampaignsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Messaging.GetV1CampaignsAsResult(new GetV1CampaignsRequest
{
    ProgramId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CampaignList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1CampaignsRequest](src/AffiliaterailCom/Requests/Messaging/GetV1CampaignsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CampaignList](src/AffiliaterailCom/Models/CampaignList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1CampaignsError](src/AffiliaterailCom/Errors/GetV1CampaignsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CampaignList, GetV1CampaignsError&gt;&gt; GetV1CampaignsAsResult(GetV1CampaignsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Campaign&gt; GetV1CampaignsById(GetV1CampaignsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Messaging.GetV1CampaignsById(new GetV1CampaignsByIdRequest
    {
        Id = "some example string",
        ProgramId = "some example string",
    });
    // TODO: Handle 'response' of type Campaign
}
catch (ApiException<GetV1CampaignsByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Messaging.GetV1CampaignsByIdAsResult(new GetV1CampaignsByIdRequest
{
    Id = "some example string",
    ProgramId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Campaign
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1CampaignsByIdRequest](src/AffiliaterailCom/Requests/Messaging/GetV1CampaignsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Campaign](src/AffiliaterailCom/Models/Campaign.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1CampaignsByIdError](src/AffiliaterailCom/Errors/GetV1CampaignsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Campaign, GetV1CampaignsByIdError&gt;&gt; GetV1CampaignsByIdAsResult(GetV1CampaignsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SequenceList&gt; GetV1Sequences(GetV1SequencesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Every sequence with its trigger, step count and enrolment counts.

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Messaging.GetV1Sequences(new GetV1SequencesRequest
    {
        ProgramId = "some example string",
    });
    // TODO: Handle 'response' of type SequenceList
}
catch (ApiException<GetV1SequencesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Messaging.GetV1SequencesAsResult(new GetV1SequencesRequest
{
    ProgramId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SequenceList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1SequencesRequest](src/AffiliaterailCom/Requests/Messaging/GetV1SequencesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SequenceList](src/AffiliaterailCom/Models/SequenceList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1SequencesError](src/AffiliaterailCom/Errors/GetV1SequencesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SequenceList, GetV1SequencesError&gt;&gt; GetV1SequencesAsResult(GetV1SequencesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Campaign&gt; PostV1CampaignsByIdSend(PostV1CampaignsByIdSendRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends a draft or paused campaign now, to the audience saved on it: the audience is queued atomically and the sender runs exactly as the dashboard's Send button. Refused when nobody matches the audience or the campaign is not sendable from its current state.

**Scope:** `write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Messaging.PostV1CampaignsByIdSend(new PostV1CampaignsByIdSendRequest
    {
        Id = "some example string",
        Body = new CampaignSend { ProgramId = "some example string" },
    });
    // TODO: Handle 'response' of type Campaign
}
catch (ApiException<PostV1CampaignsByIdSendError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Messaging.PostV1CampaignsByIdSendAsResult(new PostV1CampaignsByIdSendRequest
{
    Id = "some example string",
    Body = new CampaignSend { ProgramId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Campaign
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1CampaignsByIdSendRequest](src/AffiliaterailCom/Requests/Messaging/PostV1CampaignsByIdSendRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Campaign](src/AffiliaterailCom/Models/Campaign.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1CampaignsByIdSendError](src/AffiliaterailCom/Errors/PostV1CampaignsByIdSendError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Campaign, PostV1CampaignsByIdSendError&gt;&gt; PostV1CampaignsByIdSendAsResult(PostV1CampaignsByIdSendRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Sequence&gt; PostV1SequencesByIdPause(PostV1SequencesByIdPauseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Nobody is dropped: a paused sequence advances nobody, and resuming carries each partner on from the step they were on.

**Scope:** `write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Messaging.PostV1SequencesByIdPause(new PostV1SequencesByIdPauseRequest
    {
        Id = "some example string",
        Body = new SequenceAction { ProgramId = "some example string" },
    });
    // TODO: Handle 'response' of type Sequence
}
catch (ApiException<PostV1SequencesByIdPauseError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Messaging.PostV1SequencesByIdPauseAsResult(new PostV1SequencesByIdPauseRequest
{
    Id = "some example string",
    Body = new SequenceAction { ProgramId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Sequence
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1SequencesByIdPauseRequest](src/AffiliaterailCom/Requests/Messaging/PostV1SequencesByIdPauseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Sequence](src/AffiliaterailCom/Models/Sequence.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1SequencesByIdPauseError](src/AffiliaterailCom/Errors/PostV1SequencesByIdPauseError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Sequence, PostV1SequencesByIdPauseError&gt;&gt; PostV1SequencesByIdPauseAsResult(PostV1SequencesByIdPauseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Sequence&gt; PostV1SequencesByIdResume(PostV1SequencesByIdResumeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Turns a paused sequence back on. Each enrolled partner carries on from the step they were on.

**Scope:** `write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Messaging.PostV1SequencesByIdResume(new PostV1SequencesByIdResumeRequest
    {
        Id = "some example string",
        Body = new SequenceResume { ProgramId = "some example string" },
    });
    // TODO: Handle 'response' of type Sequence
}
catch (ApiException<PostV1SequencesByIdResumeError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Messaging.PostV1SequencesByIdResumeAsResult(new PostV1SequencesByIdResumeRequest
{
    Id = "some example string",
    Body = new SequenceResume { ProgramId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Sequence
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1SequencesByIdResumeRequest](src/AffiliaterailCom/Requests/Messaging/PostV1SequencesByIdResumeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Sequence](src/AffiliaterailCom/Models/Sequence.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1SequencesByIdResumeError](src/AffiliaterailCom/Errors/PostV1SequencesByIdResumeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Sequence, PostV1SequencesByIdResumeError&gt;&gt; PostV1SequencesByIdResumeAsResult(PostV1SequencesByIdResumeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Partners

> Source: [Partners](src/AffiliaterailCom/Api/Partners.cs)

<details>
<summary><code>Task&lt;Deleted&gt; DeleteV1PartnersById(DeleteV1PartnersByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the partner and everything attributed to them: links, referrals, customers, commissions, payouts. Not reversible.

**Scope:** `partners:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Partners.DeleteV1PartnersById(new DeleteV1PartnersByIdRequest
    {
        Id = "part_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type Deleted
}
catch (ApiException<DeleteV1PartnersByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Partners.DeleteV1PartnersByIdAsResult(new DeleteV1PartnersByIdRequest
{
    Id = "part_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Deleted
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteV1PartnersByIdRequest](src/AffiliaterailCom/Requests/Partners/DeleteV1PartnersByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Deleted](src/AffiliaterailCom/Models/Deleted.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[DeleteV1PartnersByIdError](src/AffiliaterailCom/Errors/DeleteV1PartnersByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Deleted, DeleteV1PartnersByIdError&gt;&gt; DeleteV1PartnersByIdAsResult(DeleteV1PartnersByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PartnerList&gt; GetV1Partners(GetV1PartnersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Partners.GetV1Partners(new GetV1PartnersRequest
    {
        ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type PartnerList
}
catch (ApiException<GetV1PartnersError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Partners.GetV1PartnersAsResult(new GetV1PartnersRequest
{
    ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PartnerList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1PartnersRequest](src/AffiliaterailCom/Requests/Partners/GetV1PartnersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PartnerList](src/AffiliaterailCom/Models/PartnerList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1PartnersError](src/AffiliaterailCom/Errors/GetV1PartnersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PartnerList, GetV1PartnersError&gt;&gt; GetV1PartnersAsResult(GetV1PartnersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Partner&gt; GetV1PartnersById(GetV1PartnersByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Partners.GetV1PartnersById(new GetV1PartnersByIdRequest
    {
        Id = "part_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type Partner
}
catch (ApiException<GetV1PartnersByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Partners.GetV1PartnersByIdAsResult(new GetV1PartnersByIdRequest
{
    Id = "part_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Partner
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1PartnersByIdRequest](src/AffiliaterailCom/Requests/Partners/GetV1PartnersByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Partner](src/AffiliaterailCom/Models/Partner.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1PartnersByIdError](src/AffiliaterailCom/Errors/GetV1PartnersByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Partner, GetV1PartnersByIdError&gt;&gt; GetV1PartnersByIdAsResult(GetV1PartnersByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Partner&gt; PostV1Partners(PostV1PartnersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a partner directly (`status: active`) or into the review queue (`status: pending`). The handle is derived from the email when omitted. A duplicate answers 409 WITH the existing partner under `existing`, so you can connect it to your system without a second lookup.

**Scope:** `partners:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Partners.PostV1Partners(new PostV1PartnersRequest
    {
        Body = new PartnerCreate { ProgramId = "some example string", Email = "user@example.com" },
    });
    // TODO: Handle 'response' of type Partner
}
catch (ApiException<PostV1PartnersError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Partners.PostV1PartnersAsResult(new PostV1PartnersRequest
{
    Body = new PartnerCreate { ProgramId = "some example string", Email = "user@example.com" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Partner
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1PartnersRequest](src/AffiliaterailCom/Requests/Partners/PostV1PartnersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Partner](src/AffiliaterailCom/Models/Partner.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1PartnersError](src/AffiliaterailCom/Errors/PostV1PartnersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Partner, PostV1PartnersError&gt;&gt; PostV1PartnersAsResult(PostV1PartnersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Partner&gt; PostV1PartnersById(PostV1PartnersByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `partners:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Partners.PostV1PartnersById(new PostV1PartnersByIdRequest
    {
        Id = "part_7uSyy9FqVLCFWrdPeZaK",
        Body = new PartnerUpdate(),
    });
    // TODO: Handle 'response' of type Partner
}
catch (ApiException<PostV1PartnersByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Partners.PostV1PartnersByIdAsResult(new PostV1PartnersByIdRequest
{
    Id = "part_7uSyy9FqVLCFWrdPeZaK",
    Body = new PartnerUpdate(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Partner
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1PartnersByIdRequest](src/AffiliaterailCom/Requests/Partners/PostV1PartnersByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Partner](src/AffiliaterailCom/Models/Partner.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1PartnersByIdError](src/AffiliaterailCom/Errors/PostV1PartnersByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Partner, PostV1PartnersByIdError&gt;&gt; PostV1PartnersByIdAsResult(PostV1PartnersByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;MagicLink&gt; PostV1PartnersByIdSso(PostV1PartnersByIdSsoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A single-use magic link that signs the partner straight into their portal. Fifteen-minute life. Drop it into your own emails or app. Needs the umbrella `write` scope: a sign-in link is a session on the partner's portal, not a partner record, so no narrower scope hands one out.

**Scope:** `write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Partners.PostV1PartnersByIdSso(new PostV1PartnersByIdSsoRequest
    {
        Id = "part_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type MagicLink
}
catch (ApiException<PostV1PartnersByIdSsoError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Partners.PostV1PartnersByIdSsoAsResult(new PostV1PartnersByIdSsoRequest
{
    Id = "part_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type MagicLink
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1PartnersByIdSsoRequest](src/AffiliaterailCom/Requests/Partners/PostV1PartnersByIdSsoRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MagicLink](src/AffiliaterailCom/Models/MagicLink.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1PartnersByIdSsoError](src/AffiliaterailCom/Errors/PostV1PartnersByIdSsoError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;MagicLink, PostV1PartnersByIdSsoError&gt;&gt; PostV1PartnersByIdSsoAsResult(PostV1PartnersByIdSsoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PayoutBatches

> Source: [PayoutBatches](src/AffiliaterailCom/Api/PayoutBatches.cs)

<details>
<summary><code>Task&lt;PayoutBatchList&gt; GetV1PayoutBatches(GetV1PayoutBatchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PayoutBatches.GetV1PayoutBatches(new GetV1PayoutBatchesRequest
    {
        ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type PayoutBatchList
}
catch (ApiException<GetV1PayoutBatchesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PayoutBatches.GetV1PayoutBatchesAsResult(new GetV1PayoutBatchesRequest
{
    ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PayoutBatchList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1PayoutBatchesRequest](src/AffiliaterailCom/Requests/PayoutBatches/GetV1PayoutBatchesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PayoutBatchList](src/AffiliaterailCom/Models/PayoutBatchList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1PayoutBatchesError](src/AffiliaterailCom/Errors/GetV1PayoutBatchesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PayoutBatchList, GetV1PayoutBatchesError&gt;&gt; GetV1PayoutBatchesAsResult(GetV1PayoutBatchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PayoutBatch&gt; GetV1PayoutBatchesById(GetV1PayoutBatchesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The payouts inside it are `GET /v1/payouts?batch_id=…`.

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PayoutBatches.GetV1PayoutBatchesById(new GetV1PayoutBatchesByIdRequest
    {
        Id = "batch_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type PayoutBatch
}
catch (ApiException<GetV1PayoutBatchesByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PayoutBatches.GetV1PayoutBatchesByIdAsResult(new GetV1PayoutBatchesByIdRequest
{
    Id = "batch_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PayoutBatch
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1PayoutBatchesByIdRequest](src/AffiliaterailCom/Requests/PayoutBatches/GetV1PayoutBatchesByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PayoutBatch](src/AffiliaterailCom/Models/PayoutBatch.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1PayoutBatchesByIdError](src/AffiliaterailCom/Errors/GetV1PayoutBatchesByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PayoutBatch, GetV1PayoutBatchesByIdError&gt;&gt; GetV1PayoutBatchesByIdAsResult(GetV1PayoutBatchesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PayoutBatchRun&gt; PostV1PayoutBatches(PostV1PayoutBatchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Turns every `due` commission up to `period_end` into payouts, one per partner per currency, netting clawbacks and applying the threshold, payout-method and tax-form checks. Idempotent per partner per month: a second run for the same month skips partners already paid and re-evaluates the not-eligible ones. Money does not move; this creates the payable set.

**Scope:** `payouts:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PayoutBatches.PostV1PayoutBatches(new PostV1PayoutBatchesRequest
    {
        Body = new PayoutBatchCreate
        {
            ProgramId = "some example string",
            PeriodEnd = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        },
    });
    // TODO: Handle 'response' of type PayoutBatchRun
}
catch (ApiException<PostV1PayoutBatchesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PayoutBatches.PostV1PayoutBatchesAsResult(new PostV1PayoutBatchesRequest
{
    Body = new PayoutBatchCreate
    {
        ProgramId = "some example string",
        PeriodEnd = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PayoutBatchRun
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1PayoutBatchesRequest](src/AffiliaterailCom/Requests/PayoutBatches/PostV1PayoutBatchesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PayoutBatchRun](src/AffiliaterailCom/Models/PayoutBatchRun.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1PayoutBatchesError](src/AffiliaterailCom/Errors/PostV1PayoutBatchesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PayoutBatchRun, PostV1PayoutBatchesError&gt;&gt; PostV1PayoutBatchesAsResult(PostV1PayoutBatchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Payouts

> Source: [Payouts](src/AffiliaterailCom/Api/Payouts.cs)

<details>
<summary><code>Task&lt;PayoutList&gt; GetV1Payouts(GetV1PayoutsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

`not_eligible` payouts carry the reason in words. Nothing is dropped silently.

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payouts.GetV1Payouts(new GetV1PayoutsRequest
    {
        ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type PayoutList
}
catch (ApiException<GetV1PayoutsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Payouts.GetV1PayoutsAsResult(new GetV1PayoutsRequest
{
    ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PayoutList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1PayoutsRequest](src/AffiliaterailCom/Requests/Payouts/GetV1PayoutsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PayoutList](src/AffiliaterailCom/Models/PayoutList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1PayoutsError](src/AffiliaterailCom/Errors/GetV1PayoutsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PayoutList, GetV1PayoutsError&gt;&gt; GetV1PayoutsAsResult(GetV1PayoutsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Payout&gt; GetV1PayoutsById(GetV1PayoutsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payouts.GetV1PayoutsById(new GetV1PayoutsByIdRequest
    {
        Id = "pyt_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type Payout
}
catch (ApiException<GetV1PayoutsByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Payouts.GetV1PayoutsByIdAsResult(new GetV1PayoutsByIdRequest
{
    Id = "pyt_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Payout
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1PayoutsByIdRequest](src/AffiliaterailCom/Requests/Payouts/GetV1PayoutsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Payout](src/AffiliaterailCom/Models/Payout.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1PayoutsByIdError](src/AffiliaterailCom/Errors/GetV1PayoutsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Payout, GetV1PayoutsByIdError&gt;&gt; GetV1PayoutsByIdAsResult(GetV1PayoutsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Payout&gt; PostV1PayoutsByIdMarkPaid(PostV1PayoutsByIdMarkPaidRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

You paid it yourself, outside PayPal or Wise. Moves the commissions to `paid` and the money from due to paid. Allowed from `pending` and `failed`; never while a rail has it in flight, never twice.

**Scope:** `payouts:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Payouts.PostV1PayoutsByIdMarkPaid(new PostV1PayoutsByIdMarkPaidRequest
    {
        Id = "pyt_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type Payout
}
catch (ApiException<PostV1PayoutsByIdMarkPaidError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Payouts.PostV1PayoutsByIdMarkPaidAsResult(new PostV1PayoutsByIdMarkPaidRequest
{
    Id = "pyt_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Payout
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1PayoutsByIdMarkPaidRequest](src/AffiliaterailCom/Requests/Payouts/PostV1PayoutsByIdMarkPaidRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Payout](src/AffiliaterailCom/Models/Payout.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1PayoutsByIdMarkPaidError](src/AffiliaterailCom/Errors/PostV1PayoutsByIdMarkPaidError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Payout, PostV1PayoutsByIdMarkPaidError&gt;&gt; PostV1PayoutsByIdMarkPaidAsResult(PostV1PayoutsByIdMarkPaidRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Programs

> Source: [Programs](src/AffiliaterailCom/Api/Programs.cs)

<details>
<summary><code>Task&lt;ProgramList&gt; GetV1Programs(GetV1ProgramsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Every program in your organization. The one list that does not take `program_id`.

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Programs.GetV1Programs(new GetV1ProgramsRequest());
    // TODO: Handle 'response' of type ProgramList
}
catch (ApiException<GetV1ProgramsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Programs.GetV1ProgramsAsResult(new GetV1ProgramsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ProgramList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1ProgramsRequest](src/AffiliaterailCom/Requests/Programs/GetV1ProgramsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ProgramList](src/AffiliaterailCom/Models/ProgramList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1ProgramsError](src/AffiliaterailCom/Errors/GetV1ProgramsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ProgramList, GetV1ProgramsError&gt;&gt; GetV1ProgramsAsResult(GetV1ProgramsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Program&gt; GetV1ProgramsById(GetV1ProgramsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Programs.GetV1ProgramsById(new GetV1ProgramsByIdRequest
    {
        Id = "prg_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type Program
}
catch (ApiException<GetV1ProgramsByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Programs.GetV1ProgramsByIdAsResult(new GetV1ProgramsByIdRequest
{
    Id = "prg_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Program
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1ProgramsByIdRequest](src/AffiliaterailCom/Requests/Programs/GetV1ProgramsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Program](src/AffiliaterailCom/Models/Program.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1ProgramsByIdError](src/AffiliaterailCom/Errors/GetV1ProgramsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Program, GetV1ProgramsByIdError&gt;&gt; GetV1ProgramsByIdAsResult(GetV1ProgramsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Program&gt; PostV1ProgramsById(PostV1ProgramsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Settings a merchant can change from the API. Portal branding and processor connections stay in the app.

**Scope:** `write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Programs.PostV1ProgramsById(new PostV1ProgramsByIdRequest
    {
        Id = "prg_7uSyy9FqVLCFWrdPeZaK",
        Body = new ProgramUpdate(),
    });
    // TODO: Handle 'response' of type Program
}
catch (ApiException<PostV1ProgramsByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Programs.PostV1ProgramsByIdAsResult(new PostV1ProgramsByIdRequest
{
    Id = "prg_7uSyy9FqVLCFWrdPeZaK",
    Body = new ProgramUpdate(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Program
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1ProgramsByIdRequest](src/AffiliaterailCom/Requests/Programs/PostV1ProgramsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Program](src/AffiliaterailCom/Models/Program.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1ProgramsByIdError](src/AffiliaterailCom/Errors/PostV1ProgramsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Program, PostV1ProgramsByIdError&gt;&gt; PostV1ProgramsByIdAsResult(PostV1ProgramsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RecruitAffiliatesWebhooks

> Source: [RecruitAffiliatesWebhooks](src/AffiliaterailCom/Api/RecruitAffiliatesWebhooks.cs)

<details>
<summary><code>Task&lt;FinderWebhookDeleted&gt; DeleteV1FinderWebhookEndpointsById(DeleteV1FinderWebhookEndpointsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the endpoint and its delivery log. You can't undo it.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesWebhooks.DeleteV1FinderWebhookEndpointsById(
        new DeleteV1FinderWebhookEndpointsByIdRequest { Id = "fwe_7uSyy9FqVLCFWrdPeZaK" });
    // TODO: Handle 'response' of type FinderWebhookDeleted
}
catch (ApiException<DeleteV1FinderWebhookEndpointsByIdError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesWebhooks.DeleteV1FinderWebhookEndpointsByIdAsResult(
    new DeleteV1FinderWebhookEndpointsByIdRequest { Id = "fwe_7uSyy9FqVLCFWrdPeZaK" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderWebhookDeleted
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteV1FinderWebhookEndpointsByIdRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesWebhooks/DeleteV1FinderWebhookEndpointsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderWebhookDeleted](src/AffiliaterailCom/Models/FinderWebhookDeleted.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[DeleteV1FinderWebhookEndpointsByIdError](src/AffiliaterailCom/Errors/DeleteV1FinderWebhookEndpointsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderWebhookDeleted, DeleteV1FinderWebhookEndpointsByIdError&gt;&gt; DeleteV1FinderWebhookEndpointsByIdAsResult(DeleteV1FinderWebhookEndpointsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderWebhookEndpointPage&gt; GetV1FinderWebhookEndpoints(GetV1FinderWebhookEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Your endpoints, oldest first. Secrets are never listed. The events and their payloads are on the webhooks docs page.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesWebhooks.GetV1FinderWebhookEndpoints(
        new GetV1FinderWebhookEndpointsRequest { Limit = "25" });
    // TODO: Handle 'response' of type FinderWebhookEndpointPage
}
catch (ApiException<GetV1FinderWebhookEndpointsError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesWebhooks.GetV1FinderWebhookEndpointsAsResult(
    new GetV1FinderWebhookEndpointsRequest { Limit = "25" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderWebhookEndpointPage
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderWebhookEndpointsRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesWebhooks/GetV1FinderWebhookEndpointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderWebhookEndpointPage](src/AffiliaterailCom/Models/FinderWebhookEndpointPage.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderWebhookEndpointsError](src/AffiliaterailCom/Errors/GetV1FinderWebhookEndpointsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderWebhookEndpointPage, GetV1FinderWebhookEndpointsError&gt;&gt; GetV1FinderWebhookEndpointsAsResult(GetV1FinderWebhookEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderWebhookEndpoint&gt; GetV1FinderWebhookEndpointsById(GetV1FinderWebhookEndpointsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesWebhooks.GetV1FinderWebhookEndpointsById(
        new GetV1FinderWebhookEndpointsByIdRequest { Id = "fwe_7uSyy9FqVLCFWrdPeZaK" });
    // TODO: Handle 'response' of type FinderWebhookEndpoint
}
catch (ApiException<GetV1FinderWebhookEndpointsByIdError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesWebhooks.GetV1FinderWebhookEndpointsByIdAsResult(
    new GetV1FinderWebhookEndpointsByIdRequest { Id = "fwe_7uSyy9FqVLCFWrdPeZaK" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderWebhookEndpoint
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderWebhookEndpointsByIdRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesWebhooks/GetV1FinderWebhookEndpointsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderWebhookEndpoint](src/AffiliaterailCom/Models/FinderWebhookEndpoint.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderWebhookEndpointsByIdError](src/AffiliaterailCom/Errors/GetV1FinderWebhookEndpointsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderWebhookEndpoint, GetV1FinderWebhookEndpointsByIdError&gt;&gt; GetV1FinderWebhookEndpointsByIdAsResult(GetV1FinderWebhookEndpointsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderWebhookDeliveryPage&gt; GetV1FinderWebhookEndpointsByIdDeliveries(GetV1FinderWebhookEndpointsByIdDeliveriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The endpoint's last 50 deliveries, newest first, with the full request and response.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesWebhooks.GetV1FinderWebhookEndpointsByIdDeliveries(
        new GetV1FinderWebhookEndpointsByIdDeliveriesRequest { Id = "fwe_7uSyy9FqVLCFWrdPeZaK", Limit = "25" });
    // TODO: Handle 'response' of type FinderWebhookDeliveryPage
}
catch (ApiException<GetV1FinderWebhookEndpointsByIdDeliveriesError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesWebhooks.GetV1FinderWebhookEndpointsByIdDeliveriesAsResult(
    new GetV1FinderWebhookEndpointsByIdDeliveriesRequest { Id = "fwe_7uSyy9FqVLCFWrdPeZaK", Limit = "25" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderWebhookDeliveryPage
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderWebhookEndpointsByIdDeliveriesRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesWebhooks/GetV1FinderWebhookEndpointsByIdDeliveriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderWebhookDeliveryPage](src/AffiliaterailCom/Models/FinderWebhookDeliveryPage.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderWebhookEndpointsByIdDeliveriesError](src/AffiliaterailCom/Errors/GetV1FinderWebhookEndpointsByIdDeliveriesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderWebhookDeliveryPage, GetV1FinderWebhookEndpointsByIdDeliveriesError&gt;&gt; GetV1FinderWebhookEndpointsByIdDeliveriesAsResult(GetV1FinderWebhookEndpointsByIdDeliveriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderWebhookReplay&gt; PostV1FinderWebhookDeliveriesByIdReplay(PostV1FinderWebhookDeliveriesByIdReplayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends a past delivery again as a new one, with the same body and the same `webhook-id`, so a receiver that skips repeats stays safe. Deliveries from the last 30 days only.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesWebhooks.PostV1FinderWebhookDeliveriesByIdReplay(
        new PostV1FinderWebhookDeliveriesByIdReplayRequest { Id = "fwd_7uSyy9FqVLCFWrdPeZaK" });
    // TODO: Handle 'response' of type FinderWebhookReplay
}
catch (ApiException<PostV1FinderWebhookDeliveriesByIdReplayError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesWebhooks.PostV1FinderWebhookDeliveriesByIdReplayAsResult(
    new PostV1FinderWebhookDeliveriesByIdReplayRequest { Id = "fwd_7uSyy9FqVLCFWrdPeZaK" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderWebhookReplay
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderWebhookDeliveriesByIdReplayRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesWebhooks/PostV1FinderWebhookDeliveriesByIdReplayRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderWebhookReplay](src/AffiliaterailCom/Models/FinderWebhookReplay.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderWebhookDeliveriesByIdReplayError](src/AffiliaterailCom/Errors/PostV1FinderWebhookDeliveriesByIdReplayError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderWebhookReplay, PostV1FinderWebhookDeliveriesByIdReplayError&gt;&gt; PostV1FinderWebhookDeliveriesByIdReplayAsResult(PostV1FinderWebhookDeliveriesByIdReplayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderWebhookEndpointWithSecret&gt; PostV1FinderWebhookEndpoints(PostV1FinderWebhookEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A public https:// address, or a Slack incoming webhook address with `kind: "slack"`. The answer carries `secret` this once. A test key always makes a test endpoint.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesWebhooks.PostV1FinderWebhookEndpoints(
        new PostV1FinderWebhookEndpointsRequest
        {
            Body = new FinderWebhookEndpointCreate { Url = "some example string" },
        });
    // TODO: Handle 'response' of type FinderWebhookEndpointWithSecret
}
catch (ApiException<PostV1FinderWebhookEndpointsError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesWebhooks.PostV1FinderWebhookEndpointsAsResult(
    new PostV1FinderWebhookEndpointsRequest { Body = new FinderWebhookEndpointCreate { Url = "some example string" } });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderWebhookEndpointWithSecret
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderWebhookEndpointsRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesWebhooks/PostV1FinderWebhookEndpointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderWebhookEndpointWithSecret](src/AffiliaterailCom/Models/FinderWebhookEndpointWithSecret.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderWebhookEndpointsError](src/AffiliaterailCom/Errors/PostV1FinderWebhookEndpointsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderWebhookEndpointWithSecret, PostV1FinderWebhookEndpointsError&gt;&gt; PostV1FinderWebhookEndpointsAsResult(PostV1FinderWebhookEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderWebhookEndpoint&gt; PostV1FinderWebhookEndpointsById(PostV1FinderWebhookEndpointsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

`enabled: false` stops deliveries. Turn it back on and it gets what happens next. Events from while it was off aren't sent.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesWebhooks.PostV1FinderWebhookEndpointsById(
        new PostV1FinderWebhookEndpointsByIdRequest
        {
            Id = "fwe_7uSyy9FqVLCFWrdPeZaK",
            Body = new FinderWebhookEndpointUpdate { Enabled = true },
        });
    // TODO: Handle 'response' of type FinderWebhookEndpoint
}
catch (ApiException<PostV1FinderWebhookEndpointsByIdError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesWebhooks.PostV1FinderWebhookEndpointsByIdAsResult(
    new PostV1FinderWebhookEndpointsByIdRequest
    {
        Id = "fwe_7uSyy9FqVLCFWrdPeZaK",
        Body = new FinderWebhookEndpointUpdate { Enabled = true },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderWebhookEndpoint
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderWebhookEndpointsByIdRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesWebhooks/PostV1FinderWebhookEndpointsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderWebhookEndpoint](src/AffiliaterailCom/Models/FinderWebhookEndpoint.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderWebhookEndpointsByIdError](src/AffiliaterailCom/Errors/PostV1FinderWebhookEndpointsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderWebhookEndpoint, PostV1FinderWebhookEndpointsByIdError&gt;&gt; PostV1FinderWebhookEndpointsByIdAsResult(PostV1FinderWebhookEndpointsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderWebhookEndpointWithSecret&gt; PostV1FinderWebhookEndpointsByIdRotateSecret(PostV1FinderWebhookEndpointsByIdRotateSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A new secret now. For 24 hours we sign with both, so you can swap at your own pace. The answer carries the new `secret` this once.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesWebhooks.PostV1FinderWebhookEndpointsByIdRotateSecret(
        new PostV1FinderWebhookEndpointsByIdRotateSecretRequest { Id = "fwe_7uSyy9FqVLCFWrdPeZaK" });
    // TODO: Handle 'response' of type FinderWebhookEndpointWithSecret
}
catch (ApiException<PostV1FinderWebhookEndpointsByIdRotateSecretError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesWebhooks.PostV1FinderWebhookEndpointsByIdRotateSecretAsResult(
    new PostV1FinderWebhookEndpointsByIdRotateSecretRequest { Id = "fwe_7uSyy9FqVLCFWrdPeZaK" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderWebhookEndpointWithSecret
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderWebhookEndpointsByIdRotateSecretRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesWebhooks/PostV1FinderWebhookEndpointsByIdRotateSecretRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderWebhookEndpointWithSecret](src/AffiliaterailCom/Models/FinderWebhookEndpointWithSecret.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderWebhookEndpointsByIdRotateSecretError](src/AffiliaterailCom/Errors/PostV1FinderWebhookEndpointsByIdRotateSecretError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderWebhookEndpointWithSecret, PostV1FinderWebhookEndpointsByIdRotateSecretError&gt;&gt; PostV1FinderWebhookEndpointsByIdRotateSecretAsResult(PostV1FinderWebhookEndpointsByIdRotateSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderWebhookTestResult&gt; PostV1FinderWebhookEndpointsByIdTest(PostV1FinderWebhookEndpointsByIdTestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends one sample event to the endpoint now, once, and says what came back. It's marked `livemode: false` and isn't retried. It lands in the delivery log like any other.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesWebhooks.PostV1FinderWebhookEndpointsByIdTest(
        new PostV1FinderWebhookEndpointsByIdTestRequest { Id = "fwe_7uSyy9FqVLCFWrdPeZaK" });
    // TODO: Handle 'response' of type FinderWebhookTestResult
}
catch (ApiException<PostV1FinderWebhookEndpointsByIdTestError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesWebhooks.PostV1FinderWebhookEndpointsByIdTestAsResult(
    new PostV1FinderWebhookEndpointsByIdTestRequest { Id = "fwe_7uSyy9FqVLCFWrdPeZaK" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderWebhookTestResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderWebhookEndpointsByIdTestRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesWebhooks/PostV1FinderWebhookEndpointsByIdTestRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderWebhookTestResult](src/AffiliaterailCom/Models/FinderWebhookTestResult.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderWebhookEndpointsByIdTestError](src/AffiliaterailCom/Errors/PostV1FinderWebhookEndpointsByIdTestError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderWebhookTestResult, PostV1FinderWebhookEndpointsByIdTestError&gt;&gt; PostV1FinderWebhookEndpointsByIdTestAsResult(PostV1FinderWebhookEndpointsByIdTestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RecruitAffiliatesAi

> Source: [RecruitAffiliatesAi](src/AffiliaterailCom/Api/RecruitAffiliatesAi.cs)

<details>
<summary><code>Task&lt;FinderActivityPage&gt; GetV1FinderActivity(GetV1FinderActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

What your team and the product did on a brand, newest first: stage moves, notes, owners, replies, invites and more. Filter by `verb`, `actor`, `prospect_id` and `since`. A test key sees only lines about sample prospects.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderActivity(new GetV1FinderActivityRequest
    {
        BrandId = "fbr_7uSyy9FqVLCFWrdPeZaK",
        ProspectId = "fdi_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type FinderActivityPage
}
catch (ApiException<GetV1FinderActivityError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderActivityAsResult(new GetV1FinderActivityRequest
{
    BrandId = "fbr_7uSyy9FqVLCFWrdPeZaK",
    ProspectId = "fdi_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderActivityPage
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderActivityRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderActivityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderActivityPage](src/AffiliaterailCom/Models/FinderActivityPage.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderActivityError](src/AffiliaterailCom/Errors/GetV1FinderActivityError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderActivityPage, GetV1FinderActivityError&gt;&gt; GetV1FinderActivityAsResult(GetV1FinderActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderBrandPage&gt; GetV1FinderBrands(GetV1FinderBrandsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Every brand of the organization, oldest first. The oldest is the default wherever a `brand_id` is left out.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderBrands(new GetV1FinderBrandsRequest { Limit = "25" });
    // TODO: Handle 'response' of type FinderBrandPage
}
catch (ApiException<GetV1FinderBrandsError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderBrandsAsResult(new GetV1FinderBrandsRequest { Limit = "25" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderBrandPage
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderBrandsRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderBrandsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderBrandPage](src/AffiliaterailCom/Models/FinderBrandPage.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderBrandsError](src/AffiliaterailCom/Errors/GetV1FinderBrandsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderBrandPage, GetV1FinderBrandsError&gt;&gt; GetV1FinderBrandsAsResult(GetV1FinderBrandsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderBrandDetail&gt; GetV1FinderBrandsById(GetV1FinderBrandsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The brand's profile and its scans: the latest, the one running now if any, and when the next weekly scan is due.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderBrandsById(new GetV1FinderBrandsByIdRequest
    {
        Id = "fbr_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type FinderBrandDetail
}
catch (ApiException<GetV1FinderBrandsByIdError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderBrandsByIdAsResult(new GetV1FinderBrandsByIdRequest
{
    Id = "fbr_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderBrandDetail
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderBrandsByIdRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderBrandsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderBrandDetail](src/AffiliaterailCom/Models/FinderBrandDetail.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderBrandsByIdError](src/AffiliaterailCom/Errors/GetV1FinderBrandsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderBrandDetail, GetV1FinderBrandsByIdError&gt;&gt; GetV1FinderBrandsByIdAsResult(GetV1FinderBrandsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderCampaignPage&gt; GetV1FinderCampaigns(GetV1FinderCampaignsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The brand's campaigns, newest first.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderCampaigns(new GetV1FinderCampaignsRequest
    {
        BrandId = "fbr_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type FinderCampaignPage
}
catch (ApiException<GetV1FinderCampaignsError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderCampaignsAsResult(new GetV1FinderCampaignsRequest
{
    BrandId = "fbr_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderCampaignPage
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderCampaignsRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderCampaignsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderCampaignPage](src/AffiliaterailCom/Models/FinderCampaignPage.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderCampaignsError](src/AffiliaterailCom/Errors/GetV1FinderCampaignsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderCampaignPage, GetV1FinderCampaignsError&gt;&gt; GetV1FinderCampaignsAsResult(GetV1FinderCampaignsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderCampaignDetail&gt; GetV1FinderCampaignsById(GetV1FinderCampaignsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

One campaign with its numbers: members, enrolled, sent, replied, bounced and unsubscribed.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderCampaignsById(new GetV1FinderCampaignsByIdRequest
    {
        Id = "fca_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type FinderCampaignDetail
}
catch (ApiException<GetV1FinderCampaignsByIdError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderCampaignsByIdAsResult(new GetV1FinderCampaignsByIdRequest
{
    Id = "fca_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderCampaignDetail
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderCampaignsByIdRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderCampaignsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderCampaignDetail](src/AffiliaterailCom/Models/FinderCampaignDetail.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderCampaignsByIdError](src/AffiliaterailCom/Errors/GetV1FinderCampaignsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderCampaignDetail, GetV1FinderCampaignsByIdError&gt;&gt; GetV1FinderCampaignsByIdAsResult(GetV1FinderCampaignsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderCredits&gt; GetV1FinderCredits(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Email and search credits: this period's allowance, what's spent (net of refunds), what's left and when it resets.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderCredits();
    // TODO: Handle 'response' of type FinderCredits
}
catch (ApiException<GetV1FinderCreditsError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderCreditsAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderCredits
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderCredits](src/AffiliaterailCom/Models/FinderCredits.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderCreditsError](src/AffiliaterailCom/Errors/GetV1FinderCreditsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderCredits, GetV1FinderCreditsError&gt;&gt; GetV1FinderCreditsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderCreditEntryPage&gt; GetV1FinderCreditsLedger(GetV1FinderCreditsLedgerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Every credit spent, refunded or granted, newest first. A refund names the spend it gives back in `refund_of`.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderCreditsLedger(new GetV1FinderCreditsLedgerRequest
    {
        Limit = "25",
    });
    // TODO: Handle 'response' of type FinderCreditEntryPage
}
catch (ApiException<GetV1FinderCreditsLedgerError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderCreditsLedgerAsResult(new GetV1FinderCreditsLedgerRequest
{
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderCreditEntryPage
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderCreditsLedgerRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderCreditsLedgerRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderCreditEntryPage](src/AffiliaterailCom/Models/FinderCreditEntryPage.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderCreditsLedgerError](src/AffiliaterailCom/Errors/GetV1FinderCreditsLedgerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderCreditEntryPage, GetV1FinderCreditsLedgerError&gt;&gt; GetV1FinderCreditsLedgerAsResult(GetV1FinderCreditsLedgerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderDealPage&gt; GetV1FinderDeals(GetV1FinderDealsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Saved prospects with a deal, best fit first: the Deals view.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderDeals(new GetV1FinderDealsRequest
    {
        BrandId = "fbr_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type FinderDealPage
}
catch (ApiException<GetV1FinderDealsError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderDealsAsResult(new GetV1FinderDealsRequest
{
    BrandId = "fbr_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderDealPage
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderDealsRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderDealsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderDealPage](src/AffiliaterailCom/Models/FinderDealPage.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderDealsError](src/AffiliaterailCom/Errors/GetV1FinderDealsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderDealPage, GetV1FinderDealsError&gt;&gt; GetV1FinderDealsAsResult(GetV1FinderDealsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderDealDetail&gt; GetV1FinderDealsById(GetV1FinderDealsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

One deal with every version of its terms, oldest first.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderDealsById(new GetV1FinderDealsByIdRequest
    {
        Id = "fdl_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type FinderDealDetail
}
catch (ApiException<GetV1FinderDealsByIdError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderDealsByIdAsResult(new GetV1FinderDealsByIdRequest
{
    Id = "fdl_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderDealDetail
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderDealsByIdRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderDealsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderDealDetail](src/AffiliaterailCom/Models/FinderDealDetail.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderDealsByIdError](src/AffiliaterailCom/Errors/GetV1FinderDealsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderDealDetail, GetV1FinderDealsByIdError&gt;&gt; GetV1FinderDealsByIdAsResult(GetV1FinderDealsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderExclusionPage&gt; GetV1FinderExclusions(GetV1FinderExclusionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Affiliates the brand already works with, so Discover never offers them. Email addresses marked do not contact are left out of this list.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderExclusions(new GetV1FinderExclusionsRequest
    {
        BrandId = "fbr_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type FinderExclusionPage
}
catch (ApiException<GetV1FinderExclusionsError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderExclusionsAsResult(new GetV1FinderExclusionsRequest
{
    BrandId = "fbr_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderExclusionPage
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderExclusionsRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderExclusionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderExclusionPage](src/AffiliaterailCom/Models/FinderExclusionPage.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderExclusionsError](src/AffiliaterailCom/Errors/GetV1FinderExclusionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderExclusionPage, GetV1FinderExclusionsError&gt;&gt; GetV1FinderExclusionsAsResult(GetV1FinderExclusionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderLanePage&gt; GetV1FinderLanes(GetV1FinderLanesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The brand's lanes, by stage and then position. A **lane** is a column your team adds inside a stage, like "Sent the sample" inside Interested. A card's `stage` is always one of the nine stages, and `lane_id` says where it sits inside it.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderLanes(new GetV1FinderLanesRequest
    {
        BrandId = "fbr_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type FinderLanePage
}
catch (ApiException<GetV1FinderLanesError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderLanesAsResult(new GetV1FinderLanesRequest
{
    BrandId = "fbr_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderLanePage
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderLanesRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderLanesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderLanePage](src/AffiliaterailCom/Models/FinderLanePage.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderLanesError](src/AffiliaterailCom/Errors/GetV1FinderLanesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderLanePage, GetV1FinderLanesError&gt;&gt; GetV1FinderLanesAsResult(GetV1FinderLanesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderListPage&gt; GetV1FinderLists(GetV1FinderListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The brand's lists, oldest first, each with how many saved prospects are on it.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderLists(new GetV1FinderListsRequest
    {
        BrandId = "fbr_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type FinderListPage
}
catch (ApiException<GetV1FinderListsError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderListsAsResult(new GetV1FinderListsRequest
{
    BrandId = "fbr_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderListPage
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderListsRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderListsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderListPage](src/AffiliaterailCom/Models/FinderListPage.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderListsError](src/AffiliaterailCom/Errors/GetV1FinderListsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderListPage, GetV1FinderListsError&gt;&gt; GetV1FinderListsAsResult(GetV1FinderListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderNotificationPage&gt; GetV1FinderNotifications(GetV1FinderNotificationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A teammate's notification timeline, newest first, up to 100. A key belongs to the organization, not a person, so this reads the account owner's unless `user_id` names another teammate.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderNotifications(new GetV1FinderNotificationsRequest
    {
        Limit = "25",
    });
    // TODO: Handle 'response' of type FinderNotificationPage
}
catch (ApiException<GetV1FinderNotificationsError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderNotificationsAsResult(new GetV1FinderNotificationsRequest
{
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderNotificationPage
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderNotificationsRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderNotificationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderNotificationPage](src/AffiliaterailCom/Models/FinderNotificationPage.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderNotificationsError](src/AffiliaterailCom/Errors/GetV1FinderNotificationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderNotificationPage, GetV1FinderNotificationsError&gt;&gt; GetV1FinderNotificationsAsResult(GetV1FinderNotificationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderPipeline&gt; GetV1FinderPipeline(GetV1FinderPipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The brand's saved prospects by stage, up to 100 cards a stage, with the board's five numbers.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderPipeline(new GetV1FinderPipelineRequest
    {
        BrandId = "fbr_7uSyy9FqVLCFWrdPeZaK",
        ListId = "fls_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type FinderPipeline
}
catch (ApiException<GetV1FinderPipelineError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderPipelineAsResult(new GetV1FinderPipelineRequest
{
    BrandId = "fbr_7uSyy9FqVLCFWrdPeZaK",
    ListId = "fls_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderPipeline
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderPipelineRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderPipelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderPipeline](src/AffiliaterailCom/Models/FinderPipeline.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderPipelineError](src/AffiliaterailCom/Errors/GetV1FinderPipelineError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderPipeline, GetV1FinderPipelineError&gt;&gt; GetV1FinderPipelineAsResult(GetV1FinderPipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderProspectPage&gt; GetV1FinderProspects(GetV1FinderProspectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The brand's prospects in one view (`discover` by default), with the app's filters and sorts. `total_count` counts the rows matching the filters. With the one list on, `discover` holds every row the scans kept, best fit first, and `possible` is always empty.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderProspects(new GetV1FinderProspectsRequest
    {
        BrandId = "fbr_7uSyy9FqVLCFWrdPeZaK",
        ListId = "fls_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type FinderProspectPage
}
catch (ApiException<GetV1FinderProspectsError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderProspectsAsResult(new GetV1FinderProspectsRequest
{
    BrandId = "fbr_7uSyy9FqVLCFWrdPeZaK",
    ListId = "fls_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderProspectPage
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderProspectsRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderProspectsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderProspectPage](src/AffiliaterailCom/Models/FinderProspectPage.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderProspectsError](src/AffiliaterailCom/Errors/GetV1FinderProspectsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderProspectPage, GetV1FinderProspectsError&gt;&gt; GetV1FinderProspectsAsResult(GetV1FinderProspectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderProspectDetail&gt; GetV1FinderProspectsById(GetV1FinderProspectsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

One prospect with the lists it is on.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderProspectsById(new GetV1FinderProspectsByIdRequest
    {
        Id = "fdi_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type FinderProspectDetail
}
catch (ApiException<GetV1FinderProspectsByIdError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderProspectsByIdAsResult(new GetV1FinderProspectsByIdRequest
{
    Id = "fdi_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderProspectDetail
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderProspectsByIdRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderProspectsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderProspectDetail](src/AffiliaterailCom/Models/FinderProspectDetail.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderProspectsByIdError](src/AffiliaterailCom/Errors/GetV1FinderProspectsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderProspectDetail, GetV1FinderProspectsByIdError&gt;&gt; GetV1FinderProspectsByIdAsResult(GetV1FinderProspectsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderActivityPage&gt; GetV1FinderProspectsByIdActivity(GetV1FinderProspectsByIdActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

One prospect's timeline, newest first. Filter by `verb` and `since`.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderProspectsByIdActivity(
        new GetV1FinderProspectsByIdActivityRequest { Id = "fdi_7uSyy9FqVLCFWrdPeZaK", Limit = "25" });
    // TODO: Handle 'response' of type FinderActivityPage
}
catch (ApiException<GetV1FinderProspectsByIdActivityError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderProspectsByIdActivityAsResult(
    new GetV1FinderProspectsByIdActivityRequest { Id = "fdi_7uSyy9FqVLCFWrdPeZaK", Limit = "25" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderActivityPage
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderProspectsByIdActivityRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderProspectsByIdActivityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderActivityPage](src/AffiliaterailCom/Models/FinderActivityPage.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderProspectsByIdActivityError](src/AffiliaterailCom/Errors/GetV1FinderProspectsByIdActivityError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderActivityPage, GetV1FinderProspectsByIdActivityError&gt;&gt; GetV1FinderProspectsByIdActivityAsResult(GetV1FinderProspectsByIdActivityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderNotePage&gt; GetV1FinderProspectsByIdNotes(GetV1FinderProspectsByIdNotesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The team's notes on one prospect, newest first. A mention of a teammate reads as @Name.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderProspectsByIdNotes(
        new GetV1FinderProspectsByIdNotesRequest { Id = "fdi_7uSyy9FqVLCFWrdPeZaK", Limit = "25" });
    // TODO: Handle 'response' of type FinderNotePage
}
catch (ApiException<GetV1FinderProspectsByIdNotesError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderProspectsByIdNotesAsResult(
    new GetV1FinderProspectsByIdNotesRequest { Id = "fdi_7uSyy9FqVLCFWrdPeZaK", Limit = "25" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderNotePage
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderProspectsByIdNotesRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderProspectsByIdNotesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderNotePage](src/AffiliaterailCom/Models/FinderNotePage.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderProspectsByIdNotesError](src/AffiliaterailCom/Errors/GetV1FinderProspectsByIdNotesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderNotePage, GetV1FinderProspectsByIdNotesError&gt;&gt; GetV1FinderProspectsByIdNotesAsResult(GetV1FinderProspectsByIdNotesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderRequestPage&gt; GetV1FinderRequests(GetV1FinderRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The last 100 requests this key made to the Recruit Affiliates API, newest first: request id, method, path, status, error code, duration and time. No bodies or query strings are kept.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderRequests(new GetV1FinderRequestsRequest
    {
        Limit = "25",
    });
    // TODO: Handle 'response' of type FinderRequestPage
}
catch (ApiException<GetV1FinderRequestsError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderRequestsAsResult(new GetV1FinderRequestsRequest
{
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderRequestPage
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderRequestsRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderRequestsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderRequestPage](src/AffiliaterailCom/Models/FinderRequestPage.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderRequestsError](src/AffiliaterailCom/Errors/GetV1FinderRequestsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderRequestPage, GetV1FinderRequestsError&gt;&gt; GetV1FinderRequestsAsResult(GetV1FinderRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderSavedProspectPage&gt; GetV1FinderSaved(GetV1FinderSavedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Saved's three views: `saved` (default), `deals` (saved with a deal) and `hidden` (ruled out, restorable).

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderSaved(new GetV1FinderSavedRequest
    {
        BrandId = "fbr_7uSyy9FqVLCFWrdPeZaK",
        ListId = "fls_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type FinderSavedProspectPage
}
catch (ApiException<GetV1FinderSavedError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderSavedAsResult(new GetV1FinderSavedRequest
{
    BrandId = "fbr_7uSyy9FqVLCFWrdPeZaK",
    ListId = "fls_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderSavedProspectPage
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderSavedRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderSavedRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderSavedProspectPage](src/AffiliaterailCom/Models/FinderSavedProspectPage.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderSavedError](src/AffiliaterailCom/Errors/GetV1FinderSavedError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderSavedProspectPage, GetV1FinderSavedError&gt;&gt; GetV1FinderSavedAsResult(GetV1FinderSavedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderSearchPage&gt; GetV1FinderSearches(GetV1FinderSearchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The brand's searches, newest first, up to 100, with how far each has got.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderSearches(new GetV1FinderSearchesRequest
    {
        BrandId = "fbr_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type FinderSearchPage
}
catch (ApiException<GetV1FinderSearchesError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderSearchesAsResult(new GetV1FinderSearchesRequest
{
    BrandId = "fbr_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderSearchPage
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderSearchesRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderSearchesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderSearchPage](src/AffiliaterailCom/Models/FinderSearchPage.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderSearchesError](src/AffiliaterailCom/Errors/GetV1FinderSearchesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderSearchPage, GetV1FinderSearchesError&gt;&gt; GetV1FinderSearchesAsResult(GetV1FinderSearchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderSearch&gt; GetV1FinderSearchesById(GetV1FinderSearchesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

One search and its state: `queued`, `running`, `done`, `failed` (credit refunded) or `stopped_at_ceiling`.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderSearchesById(new GetV1FinderSearchesByIdRequest
    {
        Id = "fsc_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type FinderSearch
}
catch (ApiException<GetV1FinderSearchesByIdError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderSearchesByIdAsResult(new GetV1FinderSearchesByIdRequest
{
    Id = "fsc_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderSearch
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderSearchesByIdRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderSearchesByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderSearch](src/AffiliaterailCom/Models/FinderSearch.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderSearchesByIdError](src/AffiliaterailCom/Errors/GetV1FinderSearchesByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderSearch, GetV1FinderSearchesByIdError&gt;&gt; GetV1FinderSearchesByIdAsResult(GetV1FinderSearchesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderSegmentPage&gt; GetV1FinderSegments(GetV1FinderSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The brand's smart segments. A **segment** is a saved filter over your saved prospects, so who is in it changes as they do. `count` and `with_email` are worked out when you ask.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderSegments(new GetV1FinderSegmentsRequest
    {
        BrandId = "fbr_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type FinderSegmentPage
}
catch (ApiException<GetV1FinderSegmentsError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderSegmentsAsResult(new GetV1FinderSegmentsRequest
{
    BrandId = "fbr_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderSegmentPage
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderSegmentsRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderSegmentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderSegmentPage](src/AffiliaterailCom/Models/FinderSegmentPage.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderSegmentsError](src/AffiliaterailCom/Errors/GetV1FinderSegmentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderSegmentPage, GetV1FinderSegmentsError&gt;&gt; GetV1FinderSegmentsAsResult(GetV1FinderSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderProspectPage&gt; GetV1FinderSegmentsByIdMembers(GetV1FinderSegmentsByIdMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The saved prospects in a segment right now, in the same shape as `GET /prospects`. A segment that reads `owner: me` means whoever made the key.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderSegmentsByIdMembers(
        new GetV1FinderSegmentsByIdMembersRequest { Id = "fseg_7uSyy9FqVLCFWrdPeZaK", Limit = "25" });
    // TODO: Handle 'response' of type FinderProspectPage
}
catch (ApiException<GetV1FinderSegmentsByIdMembersError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderSegmentsByIdMembersAsResult(
    new GetV1FinderSegmentsByIdMembersRequest { Id = "fseg_7uSyy9FqVLCFWrdPeZaK", Limit = "25" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderProspectPage
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderSegmentsByIdMembersRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderSegmentsByIdMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderProspectPage](src/AffiliaterailCom/Models/FinderProspectPage.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderSegmentsByIdMembersError](src/AffiliaterailCom/Errors/GetV1FinderSegmentsByIdMembersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderProspectPage, GetV1FinderSegmentsByIdMembersError&gt;&gt; GetV1FinderSegmentsByIdMembersAsResult(GetV1FinderSegmentsByIdMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderSettings&gt; GetV1FinderSettings(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The plan, the team's seats and the connected inboxes.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderSettings();
    // TODO: Handle 'response' of type FinderSettings
}
catch (ApiException<GetV1FinderSettingsError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderSettingsAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderSettings
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderSettings](src/AffiliaterailCom/Models/FinderSettings.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderSettingsError](src/AffiliaterailCom/Errors/GetV1FinderSettingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderSettings, GetV1FinderSettingsError&gt;&gt; GetV1FinderSettingsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderTeamMemberPage&gt; GetV1FinderTeam(GetV1FinderTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Everyone who has joined your team, owners first. Use `user_id` for a prospect's owner and a note's author; webhook events name people by `id`. Email addresses are shown only when an owner or an admin made the key.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderTeam(new GetV1FinderTeamRequest { Limit = "25" });
    // TODO: Handle 'response' of type FinderTeamMemberPage
}
catch (ApiException<GetV1FinderTeamError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderTeamAsResult(new GetV1FinderTeamRequest { Limit = "25" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderTeamMemberPage
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderTeamRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderTeamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderTeamMemberPage](src/AffiliaterailCom/Models/FinderTeamMemberPage.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderTeamError](src/AffiliaterailCom/Errors/GetV1FinderTeamError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderTeamMemberPage, GetV1FinderTeamError&gt;&gt; GetV1FinderTeamAsResult(GetV1FinderTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderThreadPage&gt; GetV1FinderThreads(GetV1FinderThreadsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Your Mailroom's threads: the ones that need a reply first, then newest first. A **thread** is one email conversation with one person. Message bodies never come back over the API. A test key gets an empty list.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderThreads(new GetV1FinderThreadsRequest
    {
        InboxId = "fin_7uSyy9FqVLCFWrdPeZaK",
        CampaignId = "fca_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type FinderThreadPage
}
catch (ApiException<GetV1FinderThreadsError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderThreadsAsResult(new GetV1FinderThreadsRequest
{
    InboxId = "fin_7uSyy9FqVLCFWrdPeZaK",
    CampaignId = "fca_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderThreadPage
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderThreadsRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderThreadsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderThreadPage](src/AffiliaterailCom/Models/FinderThreadPage.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderThreadsError](src/AffiliaterailCom/Errors/GetV1FinderThreadsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderThreadPage, GetV1FinderThreadsError&gt;&gt; GetV1FinderThreadsAsResult(GetV1FinderThreadsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderThreadDetail&gt; GetV1FinderThreadsById(GetV1FinderThreadsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

One thread and its messages, oldest first: who wrote, what kind of reply it was and when. No message bodies: read those in the Mailroom.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.GetV1FinderThreadsById(new GetV1FinderThreadsByIdRequest
    {
        Id = "fth_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type FinderThreadDetail
}
catch (ApiException<GetV1FinderThreadsByIdError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.GetV1FinderThreadsByIdAsResult(new GetV1FinderThreadsByIdRequest
{
    Id = "fth_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderThreadDetail
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1FinderThreadsByIdRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/GetV1FinderThreadsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderThreadDetail](src/AffiliaterailCom/Models/FinderThreadDetail.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1FinderThreadsByIdError](src/AffiliaterailCom/Errors/GetV1FinderThreadsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderThreadDetail, GetV1FinderThreadsByIdError&gt;&gt; GetV1FinderThreadsByIdAsResult(GetV1FinderThreadsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderAsk&gt; PostV1FinderAsk(PostV1FinderAskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Turn a sentence such as "UK bloggers who write about baby sleep and already work with my rivals" into the filters Discover has, and read the first matches. One model call on the cheap writer model, then a read. Free: it spends no credit and starts no search. It is a POST because the question is a body, not because it changes anything, so a read key may call it.

`understood` is what the question set, and only that. `not_understood` is any part no filter can hold. `matched` counts every prospect that fits, `prospects` is the first `limit` of them, best fit first.

When under 10 match and the question had a topic, `search_for_the_gap` names it: pass it to `POST /searches` to look for more, which costs a search credit. Asking never does.

Answers 404 `feature_off` while ask isn't switched on for the deployment, and 501 `ask_unavailable` when this deployment has no model key. A test key reads the sample prospects only.

**Scope:** `finder:read` (or `finder:write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.PostV1FinderAsk(new PostV1FinderAskRequest
    {
        Body = new FinderAskCreate { Question = "some example string" },
    });
    // TODO: Handle 'response' of type FinderAsk
}
catch (ApiException<PostV1FinderAskError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.PostV1FinderAskAsResult(new PostV1FinderAskRequest
{
    Body = new FinderAskCreate { Question = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderAsk
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderAskRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderAskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderAsk](src/AffiliaterailCom/Models/FinderAsk.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderAskError](src/AffiliaterailCom/Errors/PostV1FinderAskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderAsk, PostV1FinderAskError&gt;&gt; PostV1FinderAskAsResult(PostV1FinderAskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderBrand&gt; PostV1FinderBrandsById(PostV1FinderBrandsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Each field sent replaces what is there; fields left out are unchanged. Summary, competitors and keywords reach the next weekly scan. Targeting re-scores the brand's prospects before this answers.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.PostV1FinderBrandsById(new PostV1FinderBrandsByIdRequest
    {
        Id = "fbr_7uSyy9FqVLCFWrdPeZaK",
        Body = new FinderBrandUpdate(),
    });
    // TODO: Handle 'response' of type FinderBrand
}
catch (ApiException<PostV1FinderBrandsByIdError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.PostV1FinderBrandsByIdAsResult(new PostV1FinderBrandsByIdRequest
{
    Id = "fbr_7uSyy9FqVLCFWrdPeZaK",
    Body = new FinderBrandUpdate(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderBrand
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderBrandsByIdRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderBrandsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderBrand](src/AffiliaterailCom/Models/FinderBrand.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderBrandsByIdError](src/AffiliaterailCom/Errors/PostV1FinderBrandsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderBrand, PostV1FinderBrandsByIdError&gt;&gt; PostV1FinderBrandsByIdAsResult(PostV1FinderBrandsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderCampaignDetail&gt; PostV1FinderCampaigns(PostV1FinderCampaignsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A draft, with who's in checked straight away. Nothing sends: someone reviews and approves the emails, then starts it, in the app.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.PostV1FinderCampaigns(new PostV1FinderCampaignsRequest
    {
        Body = new FinderCampaignCreate { Name = "some example string", InboxId = "some example string" },
    });
    // TODO: Handle 'response' of type FinderCampaignDetail
}
catch (ApiException<PostV1FinderCampaignsError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.PostV1FinderCampaignsAsResult(new PostV1FinderCampaignsRequest
{
    Body = new FinderCampaignCreate { Name = "some example string", InboxId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderCampaignDetail
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderCampaignsRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderCampaignsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderCampaignDetail](src/AffiliaterailCom/Models/FinderCampaignDetail.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderCampaignsError](src/AffiliaterailCom/Errors/PostV1FinderCampaignsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderCampaignDetail, PostV1FinderCampaignsError&gt;&gt; PostV1FinderCampaignsAsResult(PostV1FinderCampaignsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderCampaignDetail&gt; PostV1FinderCampaignsByIdPause(PostV1FinderCampaignsByIdPauseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Only a running campaign pauses. Nothing more sends until it resumes; everything sent is kept. Pausing a paused campaign changes nothing.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.PostV1FinderCampaignsByIdPause(
        new PostV1FinderCampaignsByIdPauseRequest { Id = "fca_7uSyy9FqVLCFWrdPeZaK" });
    // TODO: Handle 'response' of type FinderCampaignDetail
}
catch (ApiException<PostV1FinderCampaignsByIdPauseError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.PostV1FinderCampaignsByIdPauseAsResult(
    new PostV1FinderCampaignsByIdPauseRequest { Id = "fca_7uSyy9FqVLCFWrdPeZaK" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderCampaignDetail
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderCampaignsByIdPauseRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderCampaignsByIdPauseRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderCampaignDetail](src/AffiliaterailCom/Models/FinderCampaignDetail.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderCampaignsByIdPauseError](src/AffiliaterailCom/Errors/PostV1FinderCampaignsByIdPauseError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderCampaignDetail, PostV1FinderCampaignsByIdPauseError&gt;&gt; PostV1FinderCampaignsByIdPauseAsResult(PostV1FinderCampaignsByIdPauseRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderCampaignDetail&gt; PostV1FinderCampaignsByIdResume(PostV1FinderCampaignsByIdResumeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Only a paused campaign resumes, and only when every check it passed at launch still passes (a 422 `preflight_failed` names the first that doesn't). The next emails go in the next sending window. Resuming a running campaign changes nothing.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.PostV1FinderCampaignsByIdResume(
        new PostV1FinderCampaignsByIdResumeRequest { Id = "fca_7uSyy9FqVLCFWrdPeZaK" });
    // TODO: Handle 'response' of type FinderCampaignDetail
}
catch (ApiException<PostV1FinderCampaignsByIdResumeError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.PostV1FinderCampaignsByIdResumeAsResult(
    new PostV1FinderCampaignsByIdResumeRequest { Id = "fca_7uSyy9FqVLCFWrdPeZaK" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderCampaignDetail
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderCampaignsByIdResumeRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderCampaignsByIdResumeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderCampaignDetail](src/AffiliaterailCom/Models/FinderCampaignDetail.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderCampaignsByIdResumeError](src/AffiliaterailCom/Errors/PostV1FinderCampaignsByIdResumeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderCampaignDetail, PostV1FinderCampaignsByIdResumeError&gt;&gt; PostV1FinderCampaignsByIdResumeAsResult(PostV1FinderCampaignsByIdResumeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderCampaignDetail&gt; PostV1FinderCampaignsByIdStop(PostV1FinderCampaignsByIdStopRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

For good: nothing else sends from it. People never reached are cancelled; everything sent is kept. Stopping a stopped campaign changes nothing.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.PostV1FinderCampaignsByIdStop(
        new PostV1FinderCampaignsByIdStopRequest { Id = "fca_7uSyy9FqVLCFWrdPeZaK" });
    // TODO: Handle 'response' of type FinderCampaignDetail
}
catch (ApiException<PostV1FinderCampaignsByIdStopError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.PostV1FinderCampaignsByIdStopAsResult(
    new PostV1FinderCampaignsByIdStopRequest { Id = "fca_7uSyy9FqVLCFWrdPeZaK" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderCampaignDetail
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderCampaignsByIdStopRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderCampaignsByIdStopRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderCampaignDetail](src/AffiliaterailCom/Models/FinderCampaignDetail.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderCampaignsByIdStopError](src/AffiliaterailCom/Errors/PostV1FinderCampaignsByIdStopError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderCampaignDetail, PostV1FinderCampaignsByIdStopError&gt;&gt; PostV1FinderCampaignsByIdStopAsResult(PostV1FinderCampaignsByIdStopRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderDealDetail&gt; PostV1FinderDeals(PostV1FinderDealsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A deal for a saved prospect, from the brand's default offer. Send `terms` to offer different ones straight away, as the next version. A prospect that already has a deal gets that deal back, with 200 instead of 201.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.PostV1FinderDeals(new PostV1FinderDealsRequest
    {
        Body = new FinderDealCreate { ProspectId = "some example string" },
    });
    // TODO: Handle 'response' of type FinderDealDetail
}
catch (ApiException<PostV1FinderDealsError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.PostV1FinderDealsAsResult(new PostV1FinderDealsRequest
{
    Body = new FinderDealCreate { ProspectId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderDealDetail
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderDealsRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderDealsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderDealDetail](src/AffiliaterailCom/Models/FinderDealDetail.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderDealsError](src/AffiliaterailCom/Errors/PostV1FinderDealsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderDealDetail, PostV1FinderDealsError&gt;&gt; PostV1FinderDealsAsResult(PostV1FinderDealsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderDealDetail&gt; PostV1FinderDealsById(PostV1FinderDealsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

New `terms` are written as the next version; once the terms are agreed they can't change (409 `deal_frozen`). The verdict, their ask and your notes can always change. Marking terms agreed is done in the app.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.PostV1FinderDealsById(new PostV1FinderDealsByIdRequest
    {
        Id = "fdl_7uSyy9FqVLCFWrdPeZaK",
        Body = new FinderDealUpdate(),
    });
    // TODO: Handle 'response' of type FinderDealDetail
}
catch (ApiException<PostV1FinderDealsByIdError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.PostV1FinderDealsByIdAsResult(new PostV1FinderDealsByIdRequest
{
    Id = "fdl_7uSyy9FqVLCFWrdPeZaK",
    Body = new FinderDealUpdate(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderDealDetail
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderDealsByIdRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderDealsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderDealDetail](src/AffiliaterailCom/Models/FinderDealDetail.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderDealsByIdError](src/AffiliaterailCom/Errors/PostV1FinderDealsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderDealDetail, PostV1FinderDealsByIdError&gt;&gt; PostV1FinderDealsByIdAsResult(PostV1FinderDealsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderExclusionResult&gt; PostV1FinderExclusions(PostV1FinderExclusionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds what is new; an entry already on the list is skipped, so sending the same file twice is safe.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.PostV1FinderExclusions(new PostV1FinderExclusionsRequest
    {
        Body = new FinderExclusionCreate
        {
            Entries = [
                new Entry { Kind = KindAffiliaterailComRecruitAffiliatesAiApi.Email, Value = "some example string" },
            ],
        },
    });
    // TODO: Handle 'response' of type FinderExclusionResult
}
catch (ApiException<PostV1FinderExclusionsError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.PostV1FinderExclusionsAsResult(new PostV1FinderExclusionsRequest
{
    Body = new FinderExclusionCreate
    {
        Entries = [
            new Entry { Kind = KindAffiliaterailComRecruitAffiliatesAiApi.Email, Value = "some example string" },
        ],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderExclusionResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderExclusionsRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderExclusionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderExclusionResult](src/AffiliaterailCom/Models/FinderExclusionResult.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderExclusionsError](src/AffiliaterailCom/Errors/PostV1FinderExclusionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderExclusionResult, PostV1FinderExclusionsError&gt;&gt; PostV1FinderExclusionsAsResult(PostV1FinderExclusionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderList&gt; PostV1FinderLists(PostV1FinderListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A list with the same name (any case) already on the brand is returned as it is, with 200 instead of 201.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.PostV1FinderLists(new PostV1FinderListsRequest
    {
        Body = new FinderListCreate { Name = "some example string" },
    });
    // TODO: Handle 'response' of type FinderList
}
catch (ApiException<PostV1FinderListsError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.PostV1FinderListsAsResult(new PostV1FinderListsRequest
{
    Body = new FinderListCreate { Name = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderListsRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderListsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderList](src/AffiliaterailCom/Models/FinderList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderListsError](src/AffiliaterailCom/Errors/PostV1FinderListsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderList, PostV1FinderListsError&gt;&gt; PostV1FinderListsAsResult(PostV1FinderListsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderListMembersResult&gt; PostV1FinderListsByIdMembers(PostV1FinderListsByIdMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Puts saved prospects on the list (`on: true`, the default) or takes them off. Prospects that aren't saved, or belong to another brand, are skipped and not counted in `changed`.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.PostV1FinderListsByIdMembers(new PostV1FinderListsByIdMembersRequest
    {
        Id = "fls_7uSyy9FqVLCFWrdPeZaK",
        Body = new FinderListMembers { Ids = ["some example string"] },
    });
    // TODO: Handle 'response' of type FinderListMembersResult
}
catch (ApiException<PostV1FinderListsByIdMembersError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.PostV1FinderListsByIdMembersAsResult(
    new PostV1FinderListsByIdMembersRequest
    {
        Id = "fls_7uSyy9FqVLCFWrdPeZaK",
        Body = new FinderListMembers { Ids = ["some example string"] },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderListMembersResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderListsByIdMembersRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderListsByIdMembersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderListMembersResult](src/AffiliaterailCom/Models/FinderListMembersResult.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderListsByIdMembersError](src/AffiliaterailCom/Errors/PostV1FinderListsByIdMembersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderListMembersResult, PostV1FinderListsByIdMembersError&gt;&gt; PostV1FinderListsByIdMembersAsResult(PostV1FinderListsByIdMembersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderLaneResult&gt; PostV1FinderPipelineByDiscoveryIdLane(PostV1FinderPipelineByDiscoveryIdLaneRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Moves a saved prospect into a lane of the stage it's in, or back to the stage's main column with `lane_id: null`. To change stage too, send `lane_id` to the stage move instead.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.PostV1FinderPipelineByDiscoveryIdLane(
        new PostV1FinderPipelineByDiscoveryIdLaneRequest
        {
            DiscoveryId = "fdi_7uSyy9FqVLCFWrdPeZaK",
            Body = new FinderLanePlacement { LaneId = "some example string" },
        });
    // TODO: Handle 'response' of type FinderLaneResult
}
catch (ApiException<PostV1FinderPipelineByDiscoveryIdLaneError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.PostV1FinderPipelineByDiscoveryIdLaneAsResult(
    new PostV1FinderPipelineByDiscoveryIdLaneRequest
    {
        DiscoveryId = "fdi_7uSyy9FqVLCFWrdPeZaK",
        Body = new FinderLanePlacement { LaneId = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderLaneResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderPipelineByDiscoveryIdLaneRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderPipelineByDiscoveryIdLaneRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderLaneResult](src/AffiliaterailCom/Models/FinderLaneResult.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderPipelineByDiscoveryIdLaneError](src/AffiliaterailCom/Errors/PostV1FinderPipelineByDiscoveryIdLaneError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderLaneResult, PostV1FinderPipelineByDiscoveryIdLaneError&gt;&gt; PostV1FinderPipelineByDiscoveryIdLaneAsResult(PostV1FinderPipelineByDiscoveryIdLaneRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderStageResult&gt; PostV1FinderPipelineByDiscoveryIdStage(PostV1FinderPipelineByDiscoveryIdStageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Moves a saved prospect to another stage, and into one of its lanes if you send `lane_id`. `declined` and `on_hold` need a `reason`. `activated` is never set by hand: agree the terms and add them to AffiliateRail in the app.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.PostV1FinderPipelineByDiscoveryIdStage(
        new PostV1FinderPipelineByDiscoveryIdStageRequest
        {
            DiscoveryId = "fdi_7uSyy9FqVLCFWrdPeZaK",
            Body = new FinderStageChange { Stage = StageFinderStageChange.Saved },
        });
    // TODO: Handle 'response' of type FinderStageResult
}
catch (ApiException<PostV1FinderPipelineByDiscoveryIdStageError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.PostV1FinderPipelineByDiscoveryIdStageAsResult(
    new PostV1FinderPipelineByDiscoveryIdStageRequest
    {
        DiscoveryId = "fdi_7uSyy9FqVLCFWrdPeZaK",
        Body = new FinderStageChange { Stage = StageFinderStageChange.Saved },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderStageResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderPipelineByDiscoveryIdStageRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderPipelineByDiscoveryIdStageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderStageResult](src/AffiliaterailCom/Models/FinderStageResult.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderPipelineByDiscoveryIdStageError](src/AffiliaterailCom/Errors/PostV1FinderPipelineByDiscoveryIdStageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderStageResult, PostV1FinderPipelineByDiscoveryIdStageError&gt;&gt; PostV1FinderPipelineByDiscoveryIdStageAsResult(PostV1FinderPipelineByDiscoveryIdStageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderProspectDetail&gt; PostV1FinderProspectsById(PostV1FinderProspectsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The notes a team keeps on a prospect: who owns it, its tags, a new note, a follow-up date and the do-not-contact mark. Each field sent is written; fields left out are unchanged. `note` adds a note to the thread rather than replacing one. Stage changes go through the pipeline.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.PostV1FinderProspectsById(new PostV1FinderProspectsByIdRequest
    {
        Id = "fdi_7uSyy9FqVLCFWrdPeZaK",
        Body = new FinderProspectUpdate(),
    });
    // TODO: Handle 'response' of type FinderProspectDetail
}
catch (ApiException<PostV1FinderProspectsByIdError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.PostV1FinderProspectsByIdAsResult(new PostV1FinderProspectsByIdRequest
{
    Id = "fdi_7uSyy9FqVLCFWrdPeZaK",
    Body = new FinderProspectUpdate(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderProspectDetail
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderProspectsByIdRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderProspectsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderProspectDetail](src/AffiliaterailCom/Models/FinderProspectDetail.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderProspectsByIdError](src/AffiliaterailCom/Errors/PostV1FinderProspectsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderProspectDetail, PostV1FinderProspectsByIdError&gt;&gt; PostV1FinderProspectsByIdAsResult(PostV1FinderProspectsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderNote&gt; PostV1FinderProspectsByIdNotes(PostV1FinderProspectsByIdNotesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a note to the prospect's thread. The author is `author_user_id` when you send one, otherwise whoever made the key, or the account owner if they've left. Mentions aren't sent from the API: an @Name stays as text.

Your team sees it in the app, and a `note.added` webhook goes out. With a test key, on a sample prospect, the note is written and the webhook goes to your test endpoints only.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.PostV1FinderProspectsByIdNotes(
        new PostV1FinderProspectsByIdNotesRequest
        {
            Id = "fdi_7uSyy9FqVLCFWrdPeZaK",
            Body = new FinderNoteCreate { Body = "some example string" },
        });
    // TODO: Handle 'response' of type FinderNote
}
catch (ApiException<PostV1FinderProspectsByIdNotesError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.PostV1FinderProspectsByIdNotesAsResult(
    new PostV1FinderProspectsByIdNotesRequest
    {
        Id = "fdi_7uSyy9FqVLCFWrdPeZaK",
        Body = new FinderNoteCreate { Body = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderNote
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderProspectsByIdNotesRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderProspectsByIdNotesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderNote](src/AffiliaterailCom/Models/FinderNote.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderProspectsByIdNotesError](src/AffiliaterailCom/Errors/PostV1FinderProspectsByIdNotesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderNote, PostV1FinderProspectsByIdNotesError&gt;&gt; PostV1FinderProspectsByIdNotesAsResult(PostV1FinderProspectsByIdNotesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderRevealResult&gt; PostV1FinderProspectsByIdRevealEmail(PostV1FinderProspectsByIdRevealEmailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Looks up the email address of one saved prospect. Spends one email credit, only when a usable address comes back: if nothing is found the credit is refunded in the same call, and `refunded` says so. A prospect already revealed costs nothing.

Send an `Idempotency-Key`: a retry with the same key answers the first result and never spends twice.

A test key answers a sample address and spends nothing.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.PostV1FinderProspectsByIdRevealEmail(
        new PostV1FinderProspectsByIdRevealEmailRequest { Id = "fdi_7uSyy9FqVLCFWrdPeZaK" });
    // TODO: Handle 'response' of type FinderRevealResult
}
catch (ApiException<PostV1FinderProspectsByIdRevealEmailError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.PostV1FinderProspectsByIdRevealEmailAsResult(
    new PostV1FinderProspectsByIdRevealEmailRequest { Id = "fdi_7uSyy9FqVLCFWrdPeZaK" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderRevealResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderProspectsByIdRevealEmailRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderProspectsByIdRevealEmailRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderRevealResult](src/AffiliaterailCom/Models/FinderRevealResult.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderProspectsByIdRevealEmailError](src/AffiliaterailCom/Errors/PostV1FinderProspectsByIdRevealEmailError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderRevealResult, PostV1FinderProspectsByIdRevealEmailError&gt;&gt; PostV1FinderProspectsByIdRevealEmailAsResult(PostV1FinderProspectsByIdRevealEmailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderHideResult&gt; PostV1FinderProspectsHide(PostV1FinderProspectsHideRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Not a fit. Soft, never a delete: the rows move to the `hidden` view and `restore` brings them back.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.PostV1FinderProspectsHide(new PostV1FinderProspectsHideRequest
    {
        Body = new FinderProspectHide { Ids = ["some example string"], Reason = Reason.SellsOwnProduct },
    });
    // TODO: Handle 'response' of type FinderHideResult
}
catch (ApiException<PostV1FinderProspectsHideError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.PostV1FinderProspectsHideAsResult(new PostV1FinderProspectsHideRequest
{
    Body = new FinderProspectHide { Ids = ["some example string"], Reason = Reason.SellsOwnProduct },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderHideResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderProspectsHideRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderProspectsHideRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderHideResult](src/AffiliaterailCom/Models/FinderHideResult.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderProspectsHideError](src/AffiliaterailCom/Errors/PostV1FinderProspectsHideError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderHideResult, PostV1FinderProspectsHideError&gt;&gt; PostV1FinderProspectsHideAsResult(PostV1FinderProspectsHideRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderRestoreResult&gt; PostV1FinderProspectsRestore(PostV1FinderProspectsRestoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.PostV1FinderProspectsRestore(new PostV1FinderProspectsRestoreRequest
    {
        Body = new FinderProspectRestore { Ids = ["some example string"] },
    });
    // TODO: Handle 'response' of type FinderRestoreResult
}
catch (ApiException<PostV1FinderProspectsRestoreError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.PostV1FinderProspectsRestoreAsResult(
    new PostV1FinderProspectsRestoreRequest { Body = new FinderProspectRestore { Ids = ["some example string"] } });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderRestoreResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderProspectsRestoreRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderProspectsRestoreRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderRestoreResult](src/AffiliaterailCom/Models/FinderRestoreResult.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderProspectsRestoreError](src/AffiliaterailCom/Errors/PostV1FinderProspectsRestoreError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderRestoreResult, PostV1FinderProspectsRestoreError&gt;&gt; PostV1FinderProspectsRestoreAsResult(PostV1FinderProspectsRestoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderSaveResult&gt; PostV1FinderProspectsSave(PostV1FinderProspectsSaveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Free: saving never spends a credit. Each newly saved prospect gets a deal from the brand's default offer; with no offer yet, `needs_offer` is true.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.PostV1FinderProspectsSave(new PostV1FinderProspectsSaveRequest
    {
        Body = new FinderProspectSave { Ids = ["some example string"] },
    });
    // TODO: Handle 'response' of type FinderSaveResult
}
catch (ApiException<PostV1FinderProspectsSaveError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.PostV1FinderProspectsSaveAsResult(new PostV1FinderProspectsSaveRequest
{
    Body = new FinderProspectSave { Ids = ["some example string"] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderSaveResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderProspectsSaveRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderProspectsSaveRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderSaveResult](src/AffiliaterailCom/Models/FinderSaveResult.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderProspectsSaveError](src/AffiliaterailCom/Errors/PostV1FinderProspectsSaveError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderSaveResult, PostV1FinderProspectsSaveError&gt;&gt; PostV1FinderProspectsSaveAsResult(PostV1FinderProspectsSaveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderSearch&gt; PostV1FinderSearches(PostV1FinderSearchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Spends one search credit and starts the search in the background. Poll `GET /searches/{id}`, then read what it found with `GET /prospects`. If the search can't start, the credit comes back straight away and the search answers `failed` with `credit_refunded: true`.

Send an `Idempotency-Key`: a retry with the same key answers the first search and never spends twice.

A test key answers a `queued` search that is stored nowhere and never runs. It spends nothing.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.PostV1FinderSearches(new PostV1FinderSearchesRequest
    {
        Body = new FinderSearchCreate { Type = TypeFinderSearchCreate.Topic, Seed = "some example string" },
    });
    // TODO: Handle 'response' of type FinderSearch
}
catch (ApiException<PostV1FinderSearchesError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.PostV1FinderSearchesAsResult(new PostV1FinderSearchesRequest
{
    Body = new FinderSearchCreate { Type = TypeFinderSearchCreate.Topic, Seed = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderSearch
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderSearchesRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderSearchesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderSearch](src/AffiliaterailCom/Models/FinderSearch.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderSearchesError](src/AffiliaterailCom/Errors/PostV1FinderSearchesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderSearch, PostV1FinderSearchesError&gt;&gt; PostV1FinderSearchesAsResult(PostV1FinderSearchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderSearch&gt; PostV1FinderSearchesClone(PostV1FinderSearchesCloneRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Clone your best affiliates, step two. Spends one search credit and looks for creators like the ones you send, on the profile you send. Leave `profile` out and the creators are read again first, free, as `POST /searches/clone-profile` would.

Poll `GET /searches/{id}` like any search. If it can't start, the credit comes back straight away and the search answers `failed` with `credit_refunded: true`. A profile with no topic, brand or hashtag is refused with `profile_empty` before anything is spent.

Send an `Idempotency-Key`: a retry with the same key answers the first search and never spends twice.

A test key answers a `queued` search that is stored nowhere and never runs. It spends nothing.

Answers 404 `feature_off` while clone search isn't switched on for the deployment.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.PostV1FinderSearchesClone(new PostV1FinderSearchesCloneRequest
    {
        Body = new FinderCloneSearchCreate { Country = "some example string" },
    });
    // TODO: Handle 'response' of type FinderSearch
}
catch (ApiException<PostV1FinderSearchesCloneError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.PostV1FinderSearchesCloneAsResult(new PostV1FinderSearchesCloneRequest
{
    Body = new FinderCloneSearchCreate { Country = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderSearch
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderSearchesCloneRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderSearchesCloneRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderSearch](src/AffiliaterailCom/Models/FinderSearch.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderSearchesCloneError](src/AffiliaterailCom/Errors/PostV1FinderSearchesCloneError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderSearch, PostV1FinderSearchesCloneError&gt;&gt; PostV1FinderSearchesCloneAsResult(PostV1FinderSearchesCloneRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FinderCloneProfile&gt; PostV1FinderSearchesCloneProfile(PostV1FinderSearchesCloneProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Clone your best affiliates, step one. Send one to ten creators you already rate, as links or as your own prospects, and get back what they have in common: topics, audience, formats, brands they promote, size and hashtags. Free: no credit is spent.

Check the profile, edit it if you like, and send it to `POST /searches/clone`. If `searchable` is false the profile has nothing to search on, so add a topic, a brand or a hashtag first.

A test key reads nobody. It parses the links like a live key and answers a profile with only the platforms filled in.

Answers 404 `feature_off` while clone search isn't switched on for the deployment.

**Scope:** `finder:write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RecruitAffiliatesAi.PostV1FinderSearchesCloneProfile(
        new PostV1FinderSearchesCloneProfileRequest { Body = new FinderCloneProfileCreate() });
    // TODO: Handle 'response' of type FinderCloneProfile
}
catch (ApiException<PostV1FinderSearchesCloneProfileError> ex)
{
    if (ex.Error.TryGetFinderError(out var error))
    {
        // TODO: Handle 'error' of type FinderError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.RecruitAffiliatesAi.PostV1FinderSearchesCloneProfileAsResult(
    new PostV1FinderSearchesCloneProfileRequest { Body = new FinderCloneProfileCreate() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FinderCloneProfile
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetFinderError(out var payload))
    {
        // TODO: Handle 'payload' of type FinderError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1FinderSearchesCloneProfileRequest](src/AffiliaterailCom/Requests/RecruitAffiliatesAi/PostV1FinderSearchesCloneProfileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FinderCloneProfile](src/AffiliaterailCom/Models/FinderCloneProfile.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1FinderSearchesCloneProfileError](src/AffiliaterailCom/Errors/PostV1FinderSearchesCloneProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FinderCloneProfile, PostV1FinderSearchesCloneProfileError&gt;&gt; PostV1FinderSearchesCloneProfileAsResult(PostV1FinderSearchesCloneProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Referrals

> Source: [Referrals](src/AffiliaterailCom/Api/Referrals.cs)

<details>
<summary><code>Task&lt;ReferralList&gt; GetV1Referrals(GetV1ReferralsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A referral is a unique visit, not a person. It moves `visit` -> `lead` -> `converted` and expires at `expires_at`, written from the program's cookie window at creation.

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Referrals.GetV1Referrals(new GetV1ReferralsRequest
    {
        ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type ReferralList
}
catch (ApiException<GetV1ReferralsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Referrals.GetV1ReferralsAsResult(new GetV1ReferralsRequest
{
    ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ReferralList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1ReferralsRequest](src/AffiliaterailCom/Requests/Referrals/GetV1ReferralsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ReferralList](src/AffiliaterailCom/Models/ReferralList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1ReferralsError](src/AffiliaterailCom/Errors/GetV1ReferralsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ReferralList, GetV1ReferralsError&gt;&gt; GetV1ReferralsAsResult(GetV1ReferralsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Referral&gt; GetV1ReferralsById(GetV1ReferralsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Referrals.GetV1ReferralsById(new GetV1ReferralsByIdRequest
    {
        Id = "ref_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type Referral
}
catch (ApiException<GetV1ReferralsByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Referrals.GetV1ReferralsByIdAsResult(new GetV1ReferralsByIdRequest
{
    Id = "ref_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Referral
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1ReferralsByIdRequest](src/AffiliaterailCom/Requests/Referrals/GetV1ReferralsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Referral](src/AffiliaterailCom/Models/Referral.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1ReferralsByIdError](src/AffiliaterailCom/Errors/GetV1ReferralsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Referral, GetV1ReferralsByIdError&gt;&gt; GetV1ReferralsByIdAsResult(GetV1ReferralsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Reports

> Source: [Reports](src/AffiliaterailCom/Api/Reports.cs)

<details>
<summary><code>Task&lt;Report&gt; GetV1Reports(GetV1ReportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Clicks, leads, customers, sales, refunds, revenue and commissions, cut by `dimension` over an inclusive range. Rows keyed `direct` are money that arrived without a partner; filtering by partner, group or tag reports that slice of the partner programme and excludes direct money. The window of the same length immediately before `from` rides along as `previous_period` with a basis-point `delta`, so a chart never needs two round trips; pass `compare=none` to skip it. `drill_down_config` says how a row's key becomes a filter.

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Reports.GetV1Reports(new GetV1ReportsRequest
    {
        ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type Report
}
catch (ApiException<GetV1ReportsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Reports.GetV1ReportsAsResult(new GetV1ReportsRequest
{
    ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Report
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1ReportsRequest](src/AffiliaterailCom/Requests/Reports/GetV1ReportsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Report](src/AffiliaterailCom/Models/Report.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1ReportsError](src/AffiliaterailCom/Errors/GetV1ReportsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Report, GetV1ReportsError&gt;&gt; GetV1ReportsAsResult(GetV1ReportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Resources

> Source: [Resources](src/AffiliaterailCom/Api/Resources.cs)

<details>
<summary><code>Task&lt;Deleted&gt; DeleteV1ResourcesById(DeleteV1ResourcesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Files also lose their stored blob, best effort.

**Scope:** `write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Resources.DeleteV1ResourcesById(new DeleteV1ResourcesByIdRequest
    {
        Id = "res_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type Deleted
}
catch (ApiException<DeleteV1ResourcesByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Resources.DeleteV1ResourcesByIdAsResult(new DeleteV1ResourcesByIdRequest
{
    Id = "res_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Deleted
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteV1ResourcesByIdRequest](src/AffiliaterailCom/Requests/Resources/DeleteV1ResourcesByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Deleted](src/AffiliaterailCom/Models/Deleted.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[DeleteV1ResourcesByIdError](src/AffiliaterailCom/Errors/DeleteV1ResourcesByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Deleted, DeleteV1ResourcesByIdError&gt;&gt; DeleteV1ResourcesByIdAsResult(DeleteV1ResourcesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ResourceList&gt; GetV1Resources(GetV1ResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Everything on the shelf, folders flattened onto each row. Empty `group_ids` and `tag_ids` mean every partner sees it.

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Resources.GetV1Resources(new GetV1ResourcesRequest
    {
        ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type ResourceList
}
catch (ApiException<GetV1ResourcesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Resources.GetV1ResourcesAsResult(new GetV1ResourcesRequest
{
    ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ResourceList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1ResourcesRequest](src/AffiliaterailCom/Requests/Resources/GetV1ResourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ResourceList](src/AffiliaterailCom/Models/ResourceList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1ResourcesError](src/AffiliaterailCom/Errors/GetV1ResourcesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ResourceList, GetV1ResourcesError&gt;&gt; GetV1ResourcesAsResult(GetV1ResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Resource&gt; GetV1ResourcesById(GetV1ResourcesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Resources.GetV1ResourcesById(new GetV1ResourcesByIdRequest
    {
        Id = "res_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type Resource
}
catch (ApiException<GetV1ResourcesByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Resources.GetV1ResourcesByIdAsResult(new GetV1ResourcesByIdRequest
{
    Id = "res_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Resource
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1ResourcesByIdRequest](src/AffiliaterailCom/Requests/Resources/GetV1ResourcesByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Resource](src/AffiliaterailCom/Models/Resource.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1ResourcesByIdError](src/AffiliaterailCom/Errors/GetV1ResourcesByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Resource, GetV1ResourcesByIdError&gt;&gt; GetV1ResourcesByIdAsResult(GetV1ResourcesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Resource&gt; PostV1Resources(PostV1ResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A link on the shelf, published straight away unless you say otherwise. File uploads happen in the dashboard.

**Scope:** `write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Resources.PostV1Resources(new PostV1ResourcesRequest
    {
        Body = new ResourceCreate
        {
            ProgramId = "some example string",
            Title = "some example string",
            Url = "https://example.com",
        },
    });
    // TODO: Handle 'response' of type Resource
}
catch (ApiException<PostV1ResourcesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Resources.PostV1ResourcesAsResult(new PostV1ResourcesRequest
{
    Body = new ResourceCreate
    {
        ProgramId = "some example string",
        Title = "some example string",
        Url = "https://example.com",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Resource
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1ResourcesRequest](src/AffiliaterailCom/Requests/Resources/PostV1ResourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Resource](src/AffiliaterailCom/Models/Resource.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1ResourcesError](src/AffiliaterailCom/Errors/PostV1ResourcesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Resource, PostV1ResourcesError&gt;&gt; PostV1ResourcesAsResult(PostV1ResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Resource&gt; PostV1ResourcesById(PostV1ResourcesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Title, folder, audience scoping and `published`; `url` on links only. Moving folders puts the resource at the end of the new one.

**Scope:** `write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Resources.PostV1ResourcesById(new PostV1ResourcesByIdRequest
    {
        Id = "res_7uSyy9FqVLCFWrdPeZaK",
        Body = new ResourceUpdate(),
    });
    // TODO: Handle 'response' of type Resource
}
catch (ApiException<PostV1ResourcesByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Resources.PostV1ResourcesByIdAsResult(new PostV1ResourcesByIdRequest
{
    Id = "res_7uSyy9FqVLCFWrdPeZaK",
    Body = new ResourceUpdate(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Resource
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1ResourcesByIdRequest](src/AffiliaterailCom/Requests/Resources/PostV1ResourcesByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Resource](src/AffiliaterailCom/Models/Resource.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1ResourcesByIdError](src/AffiliaterailCom/Errors/PostV1ResourcesByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Resource, PostV1ResourcesByIdError&gt;&gt; PostV1ResourcesByIdAsResult(PostV1ResourcesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Risk

> Source: [Risk](src/AffiliaterailCom/Api/Risk.cs)

<details>
<summary><code>Task&lt;RiskFlagList&gt; GetV1RiskFlags(GetV1RiskFlagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Highest severity first, newest first within one. `evidence` carries what the check saw. New flags are created by the risk checks, which run on plans with fraud monitoring; history stays readable on every plan.

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Risk.GetV1RiskFlags(new GetV1RiskFlagsRequest { ProgramId = "some example string" });
    // TODO: Handle 'response' of type RiskFlagList
}
catch (ApiException<GetV1RiskFlagsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Risk.GetV1RiskFlagsAsResult(new GetV1RiskFlagsRequest { ProgramId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RiskFlagList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1RiskFlagsRequest](src/AffiliaterailCom/Requests/Risk/GetV1RiskFlagsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RiskFlagList](src/AffiliaterailCom/Models/RiskFlagList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1RiskFlagsError](src/AffiliaterailCom/Errors/GetV1RiskFlagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RiskFlagList, GetV1RiskFlagsError&gt;&gt; GetV1RiskFlagsAsResult(GetV1RiskFlagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RiskFlag&gt; GetV1RiskFlagsById(GetV1RiskFlagsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Risk.GetV1RiskFlagsById(new GetV1RiskFlagsByIdRequest { Id = "some example string" });
    // TODO: Handle 'response' of type RiskFlag
}
catch (ApiException<GetV1RiskFlagsByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Risk.GetV1RiskFlagsByIdAsResult(new GetV1RiskFlagsByIdRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RiskFlag
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1RiskFlagsByIdRequest](src/AffiliaterailCom/Requests/Risk/GetV1RiskFlagsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RiskFlag](src/AffiliaterailCom/Models/RiskFlag.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1RiskFlagsByIdError](src/AffiliaterailCom/Errors/GetV1RiskFlagsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RiskFlag, GetV1RiskFlagsByIdError&gt;&gt; GetV1RiskFlagsByIdAsResult(GetV1RiskFlagsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RiskFlag&gt; PostV1RiskFlagsByIdResolve(PostV1RiskFlagsByIdResolveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Closes the flag as `resolved` (acted on) or `dismissed` (false alarm). The note is required: it is the audit trail for why a fraud signal was waved through or acted on, and the change lands in the audit log naming your API key.

**Scope:** `write`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Risk.PostV1RiskFlagsByIdResolve(new PostV1RiskFlagsByIdResolveRequest
    {
        Id = "some example string",
        Body = new RiskFlagResolve { Note = "some example string" },
    });
    // TODO: Handle 'response' of type RiskFlag
}
catch (ApiException<PostV1RiskFlagsByIdResolveError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Risk.PostV1RiskFlagsByIdResolveAsResult(new PostV1RiskFlagsByIdResolveRequest
{
    Id = "some example string",
    Body = new RiskFlagResolve { Note = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RiskFlag
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1RiskFlagsByIdResolveRequest](src/AffiliaterailCom/Requests/Risk/PostV1RiskFlagsByIdResolveRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RiskFlag](src/AffiliaterailCom/Models/RiskFlag.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1RiskFlagsByIdResolveError](src/AffiliaterailCom/Errors/PostV1RiskFlagsByIdResolveError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RiskFlag, PostV1RiskFlagsByIdResolveError&gt;&gt; PostV1RiskFlagsByIdResolveAsResult(PostV1RiskFlagsByIdResolveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Sales

> Source: [Sales](src/AffiliaterailCom/Api/Sales.cs)

<details>
<summary><code>Task&lt;SaleList&gt; GetV1Sales(GetV1SalesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sales.GetV1Sales(new GetV1SalesRequest
    {
        ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type SaleList
}
catch (ApiException<GetV1SalesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sales.GetV1SalesAsResult(new GetV1SalesRequest
{
    ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SaleList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1SalesRequest](src/AffiliaterailCom/Requests/Sales/GetV1SalesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SaleList](src/AffiliaterailCom/Models/SaleList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1SalesError](src/AffiliaterailCom/Errors/GetV1SalesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SaleList, GetV1SalesError&gt;&gt; GetV1SalesAsResult(GetV1SalesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Sale&gt; GetV1SalesById(GetV1SalesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sales.GetV1SalesById(new GetV1SalesByIdRequest { Id = "sale_7uSyy9FqVLCFWrdPeZaK" });
    // TODO: Handle 'response' of type Sale
}
catch (ApiException<GetV1SalesByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sales.GetV1SalesByIdAsResult(new GetV1SalesByIdRequest { Id = "sale_7uSyy9FqVLCFWrdPeZaK" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Sale
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1SalesByIdRequest](src/AffiliaterailCom/Requests/Sales/GetV1SalesByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Sale](src/AffiliaterailCom/Models/Sale.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1SalesByIdError](src/AffiliaterailCom/Errors/GetV1SalesByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Sale, GetV1SalesByIdError&gt;&gt; GetV1SalesByIdAsResult(GetV1SalesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SaleWithOutcome&gt; PostV1Sales(PostV1SalesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Charge -> sale -> commission -> balance, atomically, through the same writer the processor webhooks use. Idempotent on `external_charge_id`: sending the same charge twice returns the same sale with a 200 instead of a 201. `amount_minor` is gross; tax is subtracted before the rate when the program commissions on net revenue. The response says explicitly whether money followed: `activity_outcome` is `commission_created` or `sale_recorded`, and a sale that paid nobody carries machine-readable `warnings` instead of failing the call. Customer auto-enrol runs on processor webhooks, not on this endpoint. Charge ids are unique per program, so another program using the same id never affects yours. A charge id already recorded in your program in the other mode (a test-mode id sent with a live key, or the reverse) answers 409 `external_charge_id_taken` with no sale fields.

**Scope:** `commissions:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sales.PostV1Sales(new PostV1SalesRequest
    {
        Body = new SaleCreate
        {
            ProgramId = "some example string",
            CustomerId = "some example string",
            ExternalChargeId = "some example string",
            AmountMinor = 1,
            Currency = "some example string",
        },
    });
    // TODO: Handle 'response' of type SaleWithOutcome
}
catch (ApiException<PostV1SalesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sales.PostV1SalesAsResult(new PostV1SalesRequest
{
    Body = new SaleCreate
    {
        ProgramId = "some example string",
        CustomerId = "some example string",
        ExternalChargeId = "some example string",
        AmountMinor = 1,
        Currency = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SaleWithOutcome
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1SalesRequest](src/AffiliaterailCom/Requests/Sales/PostV1SalesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SaleWithOutcome](src/AffiliaterailCom/Models/SaleWithOutcome.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1SalesError](src/AffiliaterailCom/Errors/PostV1SalesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SaleWithOutcome, PostV1SalesError&gt;&gt; PostV1SalesAsResult(PostV1SalesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RefundResult&gt; PostV1SalesByIdRefund(PostV1SalesByIdRefundRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Voids the sale's unpaid commissions; an already-paid commission becomes a clawback against the partner's next balance. Replay-safe: refunding twice is a no-op.

**Scope:** `commissions:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Sales.PostV1SalesByIdRefund(new PostV1SalesByIdRefundRequest
    {
        Id = "sale_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type RefundResult
}
catch (ApiException<PostV1SalesByIdRefundError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Sales.PostV1SalesByIdRefundAsResult(new PostV1SalesByIdRefundRequest
{
    Id = "sale_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RefundResult
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1SalesByIdRefundRequest](src/AffiliaterailCom/Requests/Sales/PostV1SalesByIdRefundRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RefundResult](src/AffiliaterailCom/Models/RefundResult.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1SalesByIdRefundError](src/AffiliaterailCom/Errors/PostV1SalesByIdRefundError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RefundResult, PostV1SalesByIdRefundError&gt;&gt; PostV1SalesByIdRefundAsResult(PostV1SalesByIdRefundRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AffiliaterailCom/Api/Tags.cs)

<details>
<summary><code>Task&lt;Deleted&gt; DeleteV1TagsById(DeleteV1TagsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `partners:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.DeleteV1TagsById(new DeleteV1TagsByIdRequest { Id = "tag_7uSyy9FqVLCFWrdPeZaK" });
    // TODO: Handle 'response' of type Deleted
}
catch (ApiException<DeleteV1TagsByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.DeleteV1TagsByIdAsResult(new DeleteV1TagsByIdRequest
{
    Id = "tag_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Deleted
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteV1TagsByIdRequest](src/AffiliaterailCom/Requests/Tags/DeleteV1TagsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Deleted](src/AffiliaterailCom/Models/Deleted.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[DeleteV1TagsByIdError](src/AffiliaterailCom/Errors/DeleteV1TagsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Deleted, DeleteV1TagsByIdError&gt;&gt; DeleteV1TagsByIdAsResult(DeleteV1TagsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TagList&gt; GetV1Tags(GetV1TagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tags are the free second axis: commission rules, campaigns, notifications and resources can all target them.

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.GetV1Tags(new GetV1TagsRequest
    {
        ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type TagList
}
catch (ApiException<GetV1TagsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.GetV1TagsAsResult(new GetV1TagsRequest
{
    ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TagList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1TagsRequest](src/AffiliaterailCom/Requests/Tags/GetV1TagsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TagList](src/AffiliaterailCom/Models/TagList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1TagsError](src/AffiliaterailCom/Errors/GetV1TagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TagList, GetV1TagsError&gt;&gt; GetV1TagsAsResult(GetV1TagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Tag&gt; GetV1TagsById(GetV1TagsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.GetV1TagsById(new GetV1TagsByIdRequest { Id = "tag_7uSyy9FqVLCFWrdPeZaK" });
    // TODO: Handle 'response' of type Tag
}
catch (ApiException<GetV1TagsByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.GetV1TagsByIdAsResult(new GetV1TagsByIdRequest { Id = "tag_7uSyy9FqVLCFWrdPeZaK" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Tag
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1TagsByIdRequest](src/AffiliaterailCom/Requests/Tags/GetV1TagsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Tag](src/AffiliaterailCom/Models/Tag.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1TagsByIdError](src/AffiliaterailCom/Errors/GetV1TagsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Tag, GetV1TagsByIdError&gt;&gt; GetV1TagsByIdAsResult(GetV1TagsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Tag&gt; PostV1Tags(PostV1TagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `partners:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.PostV1Tags(new PostV1TagsRequest
    {
        Body = new TagCreate { ProgramId = "some example string", Name = "some example string" },
    });
    // TODO: Handle 'response' of type Tag
}
catch (ApiException<PostV1TagsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.PostV1TagsAsResult(new PostV1TagsRequest
{
    Body = new TagCreate { ProgramId = "some example string", Name = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Tag
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1TagsRequest](src/AffiliaterailCom/Requests/Tags/PostV1TagsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Tag](src/AffiliaterailCom/Models/Tag.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1TagsError](src/AffiliaterailCom/Errors/PostV1TagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Tag, PostV1TagsError&gt;&gt; PostV1TagsAsResult(PostV1TagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Tag&gt; PostV1TagsById(PostV1TagsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `partners:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.PostV1TagsById(new PostV1TagsByIdRequest
    {
        Id = "tag_7uSyy9FqVLCFWrdPeZaK",
        Body = new TagUpdate(),
    });
    // TODO: Handle 'response' of type Tag
}
catch (ApiException<PostV1TagsByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.PostV1TagsByIdAsResult(new PostV1TagsByIdRequest
{
    Id = "tag_7uSyy9FqVLCFWrdPeZaK",
    Body = new TagUpdate(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Tag
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1TagsByIdRequest](src/AffiliaterailCom/Requests/Tags/PostV1TagsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Tag](src/AffiliaterailCom/Models/Tag.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1TagsByIdError](src/AffiliaterailCom/Errors/PostV1TagsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Tag, PostV1TagsByIdError&gt;&gt; PostV1TagsByIdAsResult(PostV1TagsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TaxForms

> Source: [TaxForms](src/AffiliaterailCom/Api/TaxForms.cs)

<details>
<summary><code>Task&lt;TaxFormStatusList&gt; GetV1TaxFormStatuses(GetV1TaxFormStatusesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TaxForms.GetV1TaxFormStatuses(new GetV1TaxFormStatusesRequest
    {
        ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type TaxFormStatusList
}
catch (ApiException<GetV1TaxFormStatusesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TaxForms.GetV1TaxFormStatusesAsResult(new GetV1TaxFormStatusesRequest
{
    ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TaxFormStatusList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1TaxFormStatusesRequest](src/AffiliaterailCom/Requests/TaxForms/GetV1TaxFormStatusesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TaxFormStatusList](src/AffiliaterailCom/Models/TaxFormStatusList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1TaxFormStatusesError](src/AffiliaterailCom/Errors/GetV1TaxFormStatusesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TaxFormStatusList, GetV1TaxFormStatusesError&gt;&gt; GetV1TaxFormStatusesAsResult(GetV1TaxFormStatusesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;TaxFormStatus&gt; GetV1TaxFormStatusesById(GetV1TaxFormStatusesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TaxForms.GetV1TaxFormStatusesById(new GetV1TaxFormStatusesByIdRequest
    {
        Id = "tax_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type TaxFormStatus
}
catch (ApiException<GetV1TaxFormStatusesByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TaxForms.GetV1TaxFormStatusesByIdAsResult(new GetV1TaxFormStatusesByIdRequest
{
    Id = "tax_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TaxFormStatus
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1TaxFormStatusesByIdRequest](src/AffiliaterailCom/Requests/TaxForms/GetV1TaxFormStatusesByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TaxFormStatus](src/AffiliaterailCom/Models/TaxFormStatus.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1TaxFormStatusesByIdError](src/AffiliaterailCom/Errors/GetV1TaxFormStatusesByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TaxFormStatus, GetV1TaxFormStatusesByIdError&gt;&gt; GetV1TaxFormStatusesByIdAsResult(GetV1TaxFormStatusesByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## WebhookEndpoints

> Source: [WebhookEndpoints](src/AffiliaterailCom/Api/WebhookEndpoints.cs)

<details>
<summary><code>Task&lt;Deleted&gt; DeleteV1WebhookEndpointsById(DeleteV1WebhookEndpointsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `webhooks:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhookEndpoints.DeleteV1WebhookEndpointsById(new DeleteV1WebhookEndpointsByIdRequest
    {
        Id = "whe_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type Deleted
}
catch (ApiException<DeleteV1WebhookEndpointsByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhookEndpoints.DeleteV1WebhookEndpointsByIdAsResult(new DeleteV1WebhookEndpointsByIdRequest
{
    Id = "whe_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type Deleted
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteV1WebhookEndpointsByIdRequest](src/AffiliaterailCom/Requests/WebhookEndpoints/DeleteV1WebhookEndpointsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Deleted](src/AffiliaterailCom/Models/Deleted.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[DeleteV1WebhookEndpointsByIdError](src/AffiliaterailCom/Errors/DeleteV1WebhookEndpointsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;Deleted, DeleteV1WebhookEndpointsByIdError&gt;&gt; DeleteV1WebhookEndpointsByIdAsResult(DeleteV1WebhookEndpointsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WebhookEndpointList&gt; GetV1WebhookEndpoints(GetV1WebhookEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The event catalogue, payload examples and signature verification are published at https://app.affiliaterail.com/webhooks/llms.txt.

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhookEndpoints.GetV1WebhookEndpoints(new GetV1WebhookEndpointsRequest
    {
        ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
        Limit = "25",
    });
    // TODO: Handle 'response' of type WebhookEndpointList
}
catch (ApiException<GetV1WebhookEndpointsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhookEndpoints.GetV1WebhookEndpointsAsResult(new GetV1WebhookEndpointsRequest
{
    ProgramId = "prg_7uSyy9FqVLCFWrdPeZaK",
    Limit = "25",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type WebhookEndpointList
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1WebhookEndpointsRequest](src/AffiliaterailCom/Requests/WebhookEndpoints/GetV1WebhookEndpointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WebhookEndpointList](src/AffiliaterailCom/Models/WebhookEndpointList.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1WebhookEndpointsError](src/AffiliaterailCom/Errors/GetV1WebhookEndpointsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;WebhookEndpointList, GetV1WebhookEndpointsError&gt;&gt; GetV1WebhookEndpointsAsResult(GetV1WebhookEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WebhookEndpoint&gt; GetV1WebhookEndpointsById(GetV1WebhookEndpointsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhookEndpoints.GetV1WebhookEndpointsById(new GetV1WebhookEndpointsByIdRequest
    {
        Id = "whe_7uSyy9FqVLCFWrdPeZaK",
    });
    // TODO: Handle 'response' of type WebhookEndpoint
}
catch (ApiException<GetV1WebhookEndpointsByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhookEndpoints.GetV1WebhookEndpointsByIdAsResult(new GetV1WebhookEndpointsByIdRequest
{
    Id = "whe_7uSyy9FqVLCFWrdPeZaK",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type WebhookEndpoint
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1WebhookEndpointsByIdRequest](src/AffiliaterailCom/Requests/WebhookEndpoints/GetV1WebhookEndpointsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WebhookEndpoint](src/AffiliaterailCom/Models/WebhookEndpoint.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1WebhookEndpointsByIdError](src/AffiliaterailCom/Errors/GetV1WebhookEndpointsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;WebhookEndpoint, GetV1WebhookEndpointsByIdError&gt;&gt; GetV1WebhookEndpointsByIdAsResult(GetV1WebhookEndpointsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1WebhookEndpointsDeliveriesResponse&gt; GetV1WebhookEndpointsByIdDeliveries(GetV1WebhookEndpointsByIdDeliveriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The last 50 attempts: status, attempt count, response code, and the exact body we sent.

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhookEndpoints.GetV1WebhookEndpointsByIdDeliveries(
        new GetV1WebhookEndpointsByIdDeliveriesRequest { Id = "whe_7uSyy9FqVLCFWrdPeZaK" });
    // TODO: Handle 'response' of type V1WebhookEndpointsDeliveriesResponse
}
catch (ApiException<GetV1WebhookEndpointsByIdDeliveriesError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhookEndpoints.GetV1WebhookEndpointsByIdDeliveriesAsResult(
    new GetV1WebhookEndpointsByIdDeliveriesRequest { Id = "whe_7uSyy9FqVLCFWrdPeZaK" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type V1WebhookEndpointsDeliveriesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetV1WebhookEndpointsByIdDeliveriesRequest](src/AffiliaterailCom/Requests/WebhookEndpoints/GetV1WebhookEndpointsByIdDeliveriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1WebhookEndpointsDeliveriesResponse](src/AffiliaterailCom/Models/V1WebhookEndpointsDeliveriesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1WebhookEndpointsByIdDeliveriesError](src/AffiliaterailCom/Errors/GetV1WebhookEndpointsByIdDeliveriesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;V1WebhookEndpointsDeliveriesResponse, GetV1WebhookEndpointsByIdDeliveriesError&gt;&gt; GetV1WebhookEndpointsByIdDeliveriesAsResult(GetV1WebhookEndpointsByIdDeliveriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1WebhookEventsResponse&gt; GetV1WebhookEvents(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Every event type an endpoint can subscribe to, with a description and an example payload.

**Scope:** `read`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhookEndpoints.GetV1WebhookEvents();
    // TODO: Handle 'response' of type V1WebhookEventsResponse
}
catch (ApiException<GetV1WebhookEventsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhookEndpoints.GetV1WebhookEventsAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type V1WebhookEventsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1WebhookEventsResponse](src/AffiliaterailCom/Models/V1WebhookEventsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[GetV1WebhookEventsError](src/AffiliaterailCom/Errors/GetV1WebhookEventsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;V1WebhookEventsResponse, GetV1WebhookEventsError&gt;&gt; GetV1WebhookEventsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1WebhookDeliveriesReplayResponse&gt; PostV1WebhookDeliveriesByIdReplay(PostV1WebhookDeliveriesByIdReplayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Queues a fresh delivery carrying the original payload and the original `webhook-id`, so a consumer that de-duplicates is unaffected. The original log row stays exactly as it was.

**Scope:** `webhooks:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhookEndpoints.PostV1WebhookDeliveriesByIdReplay(
        new PostV1WebhookDeliveriesByIdReplayRequest { Id = "whd_7uSyy9FqVLCFWrdPeZaK" });
    // TODO: Handle 'response' of type V1WebhookDeliveriesReplayResponse
}
catch (ApiException<PostV1WebhookDeliveriesByIdReplayError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhookEndpoints.PostV1WebhookDeliveriesByIdReplayAsResult(
    new PostV1WebhookDeliveriesByIdReplayRequest { Id = "whd_7uSyy9FqVLCFWrdPeZaK" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type V1WebhookDeliveriesReplayResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1WebhookDeliveriesByIdReplayRequest](src/AffiliaterailCom/Requests/WebhookEndpoints/PostV1WebhookDeliveriesByIdReplayRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1WebhookDeliveriesReplayResponse](src/AffiliaterailCom/Models/V1WebhookDeliveriesReplayResponse.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1WebhookDeliveriesByIdReplayError](src/AffiliaterailCom/Errors/PostV1WebhookDeliveriesByIdReplayError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;V1WebhookDeliveriesReplayResponse, PostV1WebhookDeliveriesByIdReplayError&gt;&gt; PostV1WebhookDeliveriesByIdReplayAsResult(PostV1WebhookDeliveriesByIdReplayRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WebhookEndpoint&gt; PostV1WebhookEndpoints(PostV1WebhookEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

HTTPS, public address only. The response carries `secret` exactly once.

**Scope:** `webhooks:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhookEndpoints.PostV1WebhookEndpoints(new PostV1WebhookEndpointsRequest
    {
        Body = new WebhookEndpointCreate { ProgramId = "some example string", Url = "https://example.com" },
    });
    // TODO: Handle 'response' of type WebhookEndpoint
}
catch (ApiException<PostV1WebhookEndpointsError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhookEndpoints.PostV1WebhookEndpointsAsResult(new PostV1WebhookEndpointsRequest
{
    Body = new WebhookEndpointCreate { ProgramId = "some example string", Url = "https://example.com" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type WebhookEndpoint
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1WebhookEndpointsRequest](src/AffiliaterailCom/Requests/WebhookEndpoints/PostV1WebhookEndpointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WebhookEndpoint](src/AffiliaterailCom/Models/WebhookEndpoint.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1WebhookEndpointsError](src/AffiliaterailCom/Errors/PostV1WebhookEndpointsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;WebhookEndpoint, PostV1WebhookEndpointsError&gt;&gt; PostV1WebhookEndpointsAsResult(PostV1WebhookEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WebhookEndpoint&gt; PostV1WebhookEndpointsById(PostV1WebhookEndpointsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Scope:** `webhooks:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhookEndpoints.PostV1WebhookEndpointsById(new PostV1WebhookEndpointsByIdRequest
    {
        Id = "whe_7uSyy9FqVLCFWrdPeZaK",
        Body = new WebhookEndpointUpdate(),
    });
    // TODO: Handle 'response' of type WebhookEndpoint
}
catch (ApiException<PostV1WebhookEndpointsByIdError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhookEndpoints.PostV1WebhookEndpointsByIdAsResult(new PostV1WebhookEndpointsByIdRequest
{
    Id = "whe_7uSyy9FqVLCFWrdPeZaK",
    Body = new WebhookEndpointUpdate(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type WebhookEndpoint
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1WebhookEndpointsByIdRequest](src/AffiliaterailCom/Requests/WebhookEndpoints/PostV1WebhookEndpointsByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WebhookEndpoint](src/AffiliaterailCom/Models/WebhookEndpoint.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1WebhookEndpointsByIdError](src/AffiliaterailCom/Errors/PostV1WebhookEndpointsByIdError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;WebhookEndpoint, PostV1WebhookEndpointsByIdError&gt;&gt; PostV1WebhookEndpointsByIdAsResult(PostV1WebhookEndpointsByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;V1WebhookEndpointsPingResponse&gt; PostV1WebhookEndpointsByIdPing(PostV1WebhookEndpointsByIdPingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delivers a sample event to the endpoint right now, once, and reports what came back. If it can't be sent from here straight away, `outcome` is `pending` and `response_status` is null: the delivery is queued and goes out within five minutes, and its result appears in the delivery log. The delivery lands in the log like any other, so you can see exactly what was sent, and it carries both signature schemes.

**Scope:** `webhooks:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhookEndpoints.PostV1WebhookEndpointsByIdPing(
        new PostV1WebhookEndpointsByIdPingRequest { Id = "whe_7uSyy9FqVLCFWrdPeZaK" });
    // TODO: Handle 'response' of type V1WebhookEndpointsPingResponse
}
catch (ApiException<PostV1WebhookEndpointsByIdPingError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhookEndpoints.PostV1WebhookEndpointsByIdPingAsResult(
    new PostV1WebhookEndpointsByIdPingRequest { Id = "whe_7uSyy9FqVLCFWrdPeZaK" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type V1WebhookEndpointsPingResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1WebhookEndpointsByIdPingRequest](src/AffiliaterailCom/Requests/WebhookEndpoints/PostV1WebhookEndpointsByIdPingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[V1WebhookEndpointsPingResponse](src/AffiliaterailCom/Models/V1WebhookEndpointsPingResponse.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1WebhookEndpointsByIdPingError](src/AffiliaterailCom/Errors/PostV1WebhookEndpointsByIdPingError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;V1WebhookEndpointsPingResponse, PostV1WebhookEndpointsByIdPingError&gt;&gt; PostV1WebhookEndpointsByIdPingAsResult(PostV1WebhookEndpointsByIdPingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;WebhookEndpoint&gt; PostV1WebhookEndpointsByIdRotateSecret(PostV1WebhookEndpointsByIdRotateSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deliveries after this call are signed with the new secret, and with the old one as well for 24 hours (two `v1=` entries in `Rail-Signature`), so you can swap at your own pace.

**Scope:** `webhooks:write` (or `write`)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhookEndpoints.PostV1WebhookEndpointsByIdRotateSecret(
        new PostV1WebhookEndpointsByIdRotateSecretRequest { Id = "whe_7uSyy9FqVLCFWrdPeZaK" });
    // TODO: Handle 'response' of type WebhookEndpoint
}
catch (ApiException<PostV1WebhookEndpointsByIdRotateSecretError> ex)
{
    if (ex.Error.TryGetError(out var error))
    {
        // TODO: Handle 'error' of type Error
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WebhookEndpoints.PostV1WebhookEndpointsByIdRotateSecretAsResult(
    new PostV1WebhookEndpointsByIdRotateSecretRequest { Id = "whe_7uSyy9FqVLCFWrdPeZaK" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type WebhookEndpoint
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetError(out var payload))
    {
        // TODO: Handle 'payload' of type Error
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PostV1WebhookEndpointsByIdRotateSecretRequest](src/AffiliaterailCom/Requests/WebhookEndpoints/PostV1WebhookEndpointsByIdRotateSecretRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[WebhookEndpoint](src/AffiliaterailCom/Models/WebhookEndpoint.cs)</code>

**OnError**: <code>[ApiException](src/AffiliaterailCom/Core/Exceptions/ApiException.cs)&lt;[PostV1WebhookEndpointsByIdRotateSecretError](src/AffiliaterailCom/Errors/PostV1WebhookEndpointsByIdRotateSecretError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;WebhookEndpoint, PostV1WebhookEndpointsByIdRotateSecretError&gt;&gt; PostV1WebhookEndpointsByIdRotateSecretAsResult(PostV1WebhookEndpointsByIdRotateSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

