using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AffiliaterailCom.Core;
using AffiliaterailCom.Core.Exceptions;
using AffiliaterailCom.Core.Models;
using AffiliaterailCom.Core.Request;
using AffiliaterailCom.Core.Response;
using AffiliaterailCom.Errors;
using AffiliaterailCom.Models;
using AffiliaterailCom.Requests.Sales;

namespace AffiliaterailCom.Api;

public sealed class Sales
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Sales(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List sales
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SaleList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1SalesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Scope:</b> <c>read</c>
    /// </remarks>
    public Task<SaleList> GetV1Sales(GetV1SalesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/sales"),
            [],
            [
                new Param("program_id", request.ProgramId),
                new Param("limit", request.Limit),
                new Param("starting_after", request.StartingAfter),
                new Param("ending_before", request.EndingBefore),
                new Param("expand[]", request.Expand),
                new Param("include[]", request.Include),
                new Param("partner_id", request.PartnerId),
                new Param("customer_id", request.CustomerId),
                new Param("occurred_after", request.OccurredAfter),
                new Param("occurred_before", request.OccurredBefore),
                new Param("refunded", request.Refunded),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SaleList>(),
            GetV1SalesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List sales
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SaleList"/> of <see cref="GetV1SalesError"/> instance.</returns>
    /// <remarks>
    /// <b>Scope:</b> <c>read</c>
    /// </remarks>
    public Task<ApiResult<SaleList, GetV1SalesError>> GetV1SalesAsResult(GetV1SalesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/sales"),
            [],
            [
                new Param("program_id", request.ProgramId),
                new Param("limit", request.Limit),
                new Param("starting_after", request.StartingAfter),
                new Param("ending_before", request.EndingBefore),
                new Param("expand[]", request.Expand),
                new Param("include[]", request.Include),
                new Param("partner_id", request.PartnerId),
                new Param("customer_id", request.CustomerId),
                new Param("occurred_after", request.OccurredAfter),
                new Param("occurred_before", request.OccurredBefore),
                new Param("refunded", request.Refunded),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SaleList>(),
            GetV1SalesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a sale
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Sale"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1SalesByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Scope:</b> <c>read</c>
    /// </remarks>
    public Task<Sale> GetV1SalesById(GetV1SalesByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/sales/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("expand[]", request.Expand), new Param("include[]", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Sale>(),
            GetV1SalesByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a sale
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Sale"/> of <see cref="GetV1SalesByIdError"/> instance.</returns>
    /// <remarks>
    /// <b>Scope:</b> <c>read</c>
    /// </remarks>
    public Task<ApiResult<Sale, GetV1SalesByIdError>> GetV1SalesByIdAsResult(GetV1SalesByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/sales/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("expand[]", request.Expand), new Param("include[]", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Sale>(),
            GetV1SalesByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Record a sale
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SaleWithOutcome"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1SalesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Charge -&gt; sale -&gt; commission -&gt; balance, atomically, through the same writer the processor webhooks use. Idempotent on <c>external_charge_id</c>: sending the same charge twice returns the same sale with a 200 instead of a 201. <c>amount_minor</c> is gross; tax is subtracted before the rate when the program commissions on net revenue. The response says explicitly whether money followed: <c>activity_outcome</c> is <c>commission_created</c> or <c>sale_recorded</c>, and a sale that paid nobody carries machine-readable <c>warnings</c> instead of failing the call. Customer auto-enrol runs on processor webhooks, not on this endpoint. Charge ids are unique per program, so another program using the same id never affects yours. A charge id already recorded in your program in the other mode (a test-mode id sent with a live key, or the reverse) answers 409 <c>external_charge_id_taken</c> with no sale fields.
    /// <para>
    /// <b>Scope:</b> <c>commissions:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<SaleWithOutcome> PostV1Sales(PostV1SalesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/sales"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SaleWithOutcome>(),
            PostV1SalesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Record a sale
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SaleWithOutcome"/> of <see cref="PostV1SalesError"/> instance.</returns>
    /// <remarks>
    /// Charge -&gt; sale -&gt; commission -&gt; balance, atomically, through the same writer the processor webhooks use. Idempotent on <c>external_charge_id</c>: sending the same charge twice returns the same sale with a 200 instead of a 201. <c>amount_minor</c> is gross; tax is subtracted before the rate when the program commissions on net revenue. The response says explicitly whether money followed: <c>activity_outcome</c> is <c>commission_created</c> or <c>sale_recorded</c>, and a sale that paid nobody carries machine-readable <c>warnings</c> instead of failing the call. Customer auto-enrol runs on processor webhooks, not on this endpoint. Charge ids are unique per program, so another program using the same id never affects yours. A charge id already recorded in your program in the other mode (a test-mode id sent with a live key, or the reverse) answers 409 <c>external_charge_id_taken</c> with no sale fields.
    /// <para>
    /// <b>Scope:</b> <c>commissions:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<SaleWithOutcome, PostV1SalesError>> PostV1SalesAsResult(PostV1SalesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/sales"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SaleWithOutcome>(),
            PostV1SalesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Refund a sale
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RefundResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1SalesByIdRefundError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Voids the sale's unpaid commissions; an already-paid commission becomes a clawback against the partner's next balance. Replay-safe: refunding twice is a no-op.
    /// <para>
    /// <b>Scope:</b> <c>commissions:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<RefundResult> PostV1SalesByIdRefund(PostV1SalesByIdRefundRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/sales/{id}/refund"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RefundResult>(),
            PostV1SalesByIdRefundError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Refund a sale
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RefundResult"/> of <see cref="PostV1SalesByIdRefundError"/> instance.</returns>
    /// <remarks>
    /// Voids the sale's unpaid commissions; an already-paid commission becomes a clawback against the partner's next balance. Replay-safe: refunding twice is a no-op.
    /// <para>
    /// <b>Scope:</b> <c>commissions:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<RefundResult, PostV1SalesByIdRefundError>> PostV1SalesByIdRefundAsResult(PostV1SalesByIdRefundRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/sales/{id}/refund"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RefundResult>(),
            PostV1SalesByIdRefundError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
