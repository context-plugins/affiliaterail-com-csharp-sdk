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
using AffiliaterailCom.Requests.Commissions;

namespace AffiliaterailCom.Api;

public sealed class Commissions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Commissions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List commissions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CommissionList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1CommissionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Every commission says which rule and which branch produced it.
    /// <para>
    /// <b>Scope:</b> <c>read</c>
    /// </para>
    /// </remarks>
    public Task<CommissionList> GetV1Commissions(GetV1CommissionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/commissions"),
            [],
            [
                new Param("program_id", request.ProgramId),
                new Param("limit", request.Limit),
                new Param("starting_after", request.StartingAfter),
                new Param("ending_before", request.EndingBefore),
                new Param("expand[]", request.Expand),
                new Param("include[]", request.Include),
                new Param("partner_id", request.PartnerId),
                new Param("status", request.Status),
                new Param("sale_id", request.SaleId),
                new Param("payout_id", request.PayoutId),
                new Param("kind", request.Kind),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CommissionList>(),
            GetV1CommissionsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List commissions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CommissionList"/> of <see cref="GetV1CommissionsError"/> instance.</returns>
    /// <remarks>
    /// Every commission says which rule and which branch produced it.
    /// <para>
    /// <b>Scope:</b> <c>read</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<CommissionList, GetV1CommissionsError>> GetV1CommissionsAsResult(GetV1CommissionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/commissions"),
            [],
            [
                new Param("program_id", request.ProgramId),
                new Param("limit", request.Limit),
                new Param("starting_after", request.StartingAfter),
                new Param("ending_before", request.EndingBefore),
                new Param("expand[]", request.Expand),
                new Param("include[]", request.Include),
                new Param("partner_id", request.PartnerId),
                new Param("status", request.Status),
                new Param("sale_id", request.SaleId),
                new Param("payout_id", request.PayoutId),
                new Param("kind", request.Kind),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CommissionList>(),
            GetV1CommissionsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a commission
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Commission"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1CommissionsByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Scope:</b> <c>read</c>
    /// </remarks>
    public Task<Commission> GetV1CommissionsById(GetV1CommissionsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/commissions/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("expand[]", request.Expand), new Param("include[]", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Commission>(),
            GetV1CommissionsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a commission
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Commission"/> of <see cref="GetV1CommissionsByIdError"/> instance.</returns>
    /// <remarks>
    /// <b>Scope:</b> <c>read</c>
    /// </remarks>
    public Task<ApiResult<Commission, GetV1CommissionsByIdError>> GetV1CommissionsByIdAsResult(GetV1CommissionsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/commissions/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("expand[]", request.Expand), new Param("include[]", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Commission>(),
            GetV1CommissionsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// What matures between two dates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MaturingCommissionList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1CommissionsMaturingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Commissions whose <c>mature_at</c> falls inside the inclusive range, oldest first, straight off the maturity index. This answers the most common partner question, when am I paid: <c>approved</c> commissions become payable at <c>mature_at</c>; <c>pending</c> ones still need approval first, so filter by <c>status</c> when you only want the certain money. Amounts are integer minor units with their currency, as everywhere.
    /// <para>
    /// <b>Scope:</b> <c>read</c>
    /// </para>
    /// </remarks>
    public Task<MaturingCommissionList> GetV1CommissionsMaturing(GetV1CommissionsMaturingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/commissions/maturing"),
            [],
            [
                new Param("program_id", request.ProgramId),
                new Param("from", request.From),
                new Param("to", request.To),
                new Param("limit", request.Limit),
                new Param("starting_after", request.StartingAfter),
                new Param("ending_before", request.EndingBefore),
                new Param("expand[]", request.Expand),
                new Param("include[]", request.Include),
                new Param("partner_id", request.PartnerId),
                new Param("status", request.Status),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<MaturingCommissionList>(),
            GetV1CommissionsMaturingError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// What matures between two dates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="MaturingCommissionList"/> of <see cref="GetV1CommissionsMaturingError"/> instance.</returns>
    /// <remarks>
    /// Commissions whose <c>mature_at</c> falls inside the inclusive range, oldest first, straight off the maturity index. This answers the most common partner question, when am I paid: <c>approved</c> commissions become payable at <c>mature_at</c>; <c>pending</c> ones still need approval first, so filter by <c>status</c> when you only want the certain money. Amounts are integer minor units with their currency, as everywhere.
    /// <para>
    /// <b>Scope:</b> <c>read</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<MaturingCommissionList, GetV1CommissionsMaturingError>> GetV1CommissionsMaturingAsResult(GetV1CommissionsMaturingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/commissions/maturing"),
            [],
            [
                new Param("program_id", request.ProgramId),
                new Param("from", request.From),
                new Param("to", request.To),
                new Param("limit", request.Limit),
                new Param("starting_after", request.StartingAfter),
                new Param("ending_before", request.EndingBefore),
                new Param("expand[]", request.Expand),
                new Param("include[]", request.Include),
                new Param("partner_id", request.PartnerId),
                new Param("status", request.Status),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<MaturingCommissionList>(),
            GetV1CommissionsMaturingError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a manual commission
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Commission"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1CommissionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A commission the engine did not produce: a bonus, or a missed referral attached to a sale. Approved on creation, held for the program's holding period, audited with your reason.
    /// <para>
    /// <b>Scope:</b> <c>commissions:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<Commission> PostV1Commissions(PostV1CommissionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/commissions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Commission>(),
            PostV1CommissionsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a manual commission
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Commission"/> of <see cref="PostV1CommissionsError"/> instance.</returns>
    /// <remarks>
    /// A commission the engine did not produce: a bonus, or a missed referral attached to a sale. Approved on creation, held for the program's holding period, audited with your reason.
    /// <para>
    /// <b>Scope:</b> <c>commissions:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<Commission, PostV1CommissionsError>> PostV1CommissionsAsResult(PostV1CommissionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/commissions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Commission>(),
            PostV1CommissionsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Approve a commission
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Commission"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1CommissionsByIdApproveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <c>pending</c> -&gt; <c>approved</c>, or straight to <c>due</c> when the holding period has already run. Anything else is refused with the reason.
    /// <para>
    /// <b>Scope:</b> <c>commissions:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<Commission> PostV1CommissionsByIdApprove(PostV1CommissionsByIdApproveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/commissions/{id}/approve"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Commission>(),
            PostV1CommissionsByIdApproveError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Approve a commission
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Commission"/> of <see cref="PostV1CommissionsByIdApproveError"/> instance.</returns>
    /// <remarks>
    /// <c>pending</c> -&gt; <c>approved</c>, or straight to <c>due</c> when the holding period has already run. Anything else is refused with the reason.
    /// <para>
    /// <b>Scope:</b> <c>commissions:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<Commission, PostV1CommissionsByIdApproveError>> PostV1CommissionsByIdApproveAsResult(PostV1CommissionsByIdApproveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/commissions/{id}/approve"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Commission>(),
            PostV1CommissionsByIdApproveError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reject a commission
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Commission"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1CommissionsByIdRejectError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Unpaid only. The reason is required and lands in the audit log and the partner's view.
    /// <para>
    /// <b>Scope:</b> <c>commissions:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<Commission> PostV1CommissionsByIdReject(PostV1CommissionsByIdRejectRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/commissions/{id}/reject"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Commission>(),
            PostV1CommissionsByIdRejectError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reject a commission
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Commission"/> of <see cref="PostV1CommissionsByIdRejectError"/> instance.</returns>
    /// <remarks>
    /// Unpaid only. The reason is required and lands in the audit log and the partner's view.
    /// <para>
    /// <b>Scope:</b> <c>commissions:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<Commission, PostV1CommissionsByIdRejectError>> PostV1CommissionsByIdRejectAsResult(PostV1CommissionsByIdRejectRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/commissions/{id}/reject"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Commission>(),
            PostV1CommissionsByIdRejectError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
