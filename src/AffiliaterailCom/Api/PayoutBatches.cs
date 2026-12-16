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
using AffiliaterailCom.Requests.PayoutBatches;

namespace AffiliaterailCom.Api;

public sealed class PayoutBatches
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal PayoutBatches(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List payout batches
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PayoutBatchList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1PayoutBatchesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Scope:</b> <c>read</c>
    /// </remarks>
    public Task<PayoutBatchList> GetV1PayoutBatches(GetV1PayoutBatchesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/payout_batches"),
            [],
            [
                new Param("program_id", request.ProgramId),
                new Param("limit", request.Limit),
                new Param("starting_after", request.StartingAfter),
                new Param("ending_before", request.EndingBefore),
                new Param("expand[]", request.Expand),
                new Param("include[]", request.Include),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PayoutBatchList>(),
            GetV1PayoutBatchesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List payout batches
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PayoutBatchList"/> of <see cref="GetV1PayoutBatchesError"/> instance.</returns>
    /// <remarks>
    /// <b>Scope:</b> <c>read</c>
    /// </remarks>
    public Task<ApiResult<PayoutBatchList, GetV1PayoutBatchesError>> GetV1PayoutBatchesAsResult(GetV1PayoutBatchesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/payout_batches"),
            [],
            [
                new Param("program_id", request.ProgramId),
                new Param("limit", request.Limit),
                new Param("starting_after", request.StartingAfter),
                new Param("ending_before", request.EndingBefore),
                new Param("expand[]", request.Expand),
                new Param("include[]", request.Include),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PayoutBatchList>(),
            GetV1PayoutBatchesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a payout batch
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PayoutBatch"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1PayoutBatchesByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The payouts inside it are <c>GET /v1/payouts?batch_id=…</c>.
    /// <para>
    /// <b>Scope:</b> <c>read</c>
    /// </para>
    /// </remarks>
    public Task<PayoutBatch> GetV1PayoutBatchesById(GetV1PayoutBatchesByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/payout_batches/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PayoutBatch>(),
            GetV1PayoutBatchesByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a payout batch
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PayoutBatch"/> of <see cref="GetV1PayoutBatchesByIdError"/> instance.</returns>
    /// <remarks>
    /// The payouts inside it are <c>GET /v1/payouts?batch_id=…</c>.
    /// <para>
    /// <b>Scope:</b> <c>read</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<PayoutBatch, GetV1PayoutBatchesByIdError>> GetV1PayoutBatchesByIdAsResult(GetV1PayoutBatchesByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/payout_batches/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PayoutBatch>(),
            GetV1PayoutBatchesByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generate a payout batch
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PayoutBatchRun"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1PayoutBatchesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Turns every <c>due</c> commission up to <c>period_end</c> into payouts, one per partner per currency, netting clawbacks and applying the threshold, payout-method and tax-form checks. Idempotent per partner per month: a second run for the same month skips partners already paid and re-evaluates the not-eligible ones. Money does not move; this creates the payable set.
    /// <para>
    /// <b>Scope:</b> <c>payouts:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<PayoutBatchRun> PostV1PayoutBatches(PostV1PayoutBatchesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/payout_batches"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PayoutBatchRun>(),
            PostV1PayoutBatchesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generate a payout batch
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PayoutBatchRun"/> of <see cref="PostV1PayoutBatchesError"/> instance.</returns>
    /// <remarks>
    /// Turns every <c>due</c> commission up to <c>period_end</c> into payouts, one per partner per currency, netting clawbacks and applying the threshold, payout-method and tax-form checks. Idempotent per partner per month: a second run for the same month skips partners already paid and re-evaluates the not-eligible ones. Money does not move; this creates the payable set.
    /// <para>
    /// <b>Scope:</b> <c>payouts:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<PayoutBatchRun, PostV1PayoutBatchesError>> PostV1PayoutBatchesAsResult(PostV1PayoutBatchesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/payout_batches"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PayoutBatchRun>(),
            PostV1PayoutBatchesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
