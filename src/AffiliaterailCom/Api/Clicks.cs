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
using AffiliaterailCom.Requests.Clicks;

namespace AffiliaterailCom.Api;

public sealed class Clicks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Clicks(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List clicks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ClickList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1ClicksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Scope:</b> <c>read</c>
    /// </remarks>
    public Task<ClickList> GetV1Clicks(GetV1ClicksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clicks"),
            [],
            [
                new Param("program_id", request.ProgramId),
                new Param("limit", request.Limit),
                new Param("starting_after", request.StartingAfter),
                new Param("ending_before", request.EndingBefore),
                new Param("expand[]", request.Expand),
                new Param("include[]", request.Include),
                new Param("partner_id", request.PartnerId),
                new Param("link_id", request.LinkId),
                new Param("referral_id", request.ReferralId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ClickList>(),
            GetV1ClicksError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List clicks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ClickList"/> of <see cref="GetV1ClicksError"/> instance.</returns>
    /// <remarks>
    /// <b>Scope:</b> <c>read</c>
    /// </remarks>
    public Task<ApiResult<ClickList, GetV1ClicksError>> GetV1ClicksAsResult(GetV1ClicksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/clicks"),
            [],
            [
                new Param("program_id", request.ProgramId),
                new Param("limit", request.Limit),
                new Param("starting_after", request.StartingAfter),
                new Param("ending_before", request.EndingBefore),
                new Param("expand[]", request.Expand),
                new Param("include[]", request.Include),
                new Param("partner_id", request.PartnerId),
                new Param("link_id", request.LinkId),
                new Param("referral_id", request.ReferralId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ClickList>(),
            GetV1ClicksError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a click
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Click"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1ClicksByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Scope:</b> <c>read</c>
    /// </remarks>
    public Task<Click> GetV1ClicksById(GetV1ClicksByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clicks/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("expand[]", request.Expand), new Param("include[]", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Click>(),
            GetV1ClicksByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a click
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Click"/> of <see cref="GetV1ClicksByIdError"/> instance.</returns>
    /// <remarks>
    /// <b>Scope:</b> <c>read</c>
    /// </remarks>
    public Task<ApiResult<Click, GetV1ClicksByIdError>> GetV1ClicksByIdAsResult(GetV1ClicksByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/clicks/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("expand[]", request.Expand), new Param("include[]", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Click>(),
            GetV1ClicksByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Record a click
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Click"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1ClicksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Server-side tracking: the same resolution <c>rail.js</c> uses (handle first, then custom link values). An unknown value is a 404, not a silent drop. The same <c>visitor_token</c> across clicks joins one referral.
    /// <para>
    /// <b>Scope:</b> <c>commissions:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<Click> PostV1Clicks(PostV1ClicksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/clicks"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Click>(),
            PostV1ClicksError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Record a click
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Click"/> of <see cref="PostV1ClicksError"/> instance.</returns>
    /// <remarks>
    /// Server-side tracking: the same resolution <c>rail.js</c> uses (handle first, then custom link values). An unknown value is a 404, not a silent drop. The same <c>visitor_token</c> across clicks joins one referral.
    /// <para>
    /// <b>Scope:</b> <c>commissions:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<Click, PostV1ClicksError>> PostV1ClicksAsResult(PostV1ClicksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/clicks"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Click>(),
            PostV1ClicksError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
