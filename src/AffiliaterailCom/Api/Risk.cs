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
using AffiliaterailCom.Requests.Risk;

namespace AffiliaterailCom.Api;

public sealed class Risk
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Risk(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List risk flags
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RiskFlagList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1RiskFlagsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Highest severity first, newest first within one. <c>evidence</c> carries what the check saw. New flags are created by the risk checks, which run on plans with fraud monitoring; history stays readable on every plan.
    /// <para>
    /// <b>Scope:</b> <c>read</c>
    /// </para>
    /// </remarks>
    public Task<RiskFlagList> GetV1RiskFlags(GetV1RiskFlagsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/risk_flags"),
            [],
            [
                new Param("program_id", request.ProgramId),
                new Param("status", request.Status),
                new Param("partner_id", request.PartnerId),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RiskFlagList>(),
            GetV1RiskFlagsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List risk flags
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RiskFlagList"/> of <see cref="GetV1RiskFlagsError"/> instance.</returns>
    /// <remarks>
    /// Highest severity first, newest first within one. <c>evidence</c> carries what the check saw. New flags are created by the risk checks, which run on plans with fraud monitoring; history stays readable on every plan.
    /// <para>
    /// <b>Scope:</b> <c>read</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<RiskFlagList, GetV1RiskFlagsError>> GetV1RiskFlagsAsResult(GetV1RiskFlagsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/risk_flags"),
            [],
            [
                new Param("program_id", request.ProgramId),
                new Param("status", request.Status),
                new Param("partner_id", request.PartnerId),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RiskFlagList>(),
            GetV1RiskFlagsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a risk flag
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RiskFlag"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1RiskFlagsByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Scope:</b> <c>read</c>
    /// </remarks>
    public Task<RiskFlag> GetV1RiskFlagsById(GetV1RiskFlagsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/risk_flags/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RiskFlag>(),
            GetV1RiskFlagsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a risk flag
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RiskFlag"/> of <see cref="GetV1RiskFlagsByIdError"/> instance.</returns>
    /// <remarks>
    /// <b>Scope:</b> <c>read</c>
    /// </remarks>
    public Task<ApiResult<RiskFlag, GetV1RiskFlagsByIdError>> GetV1RiskFlagsByIdAsResult(GetV1RiskFlagsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/risk_flags/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RiskFlag>(),
            GetV1RiskFlagsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Resolve a risk flag
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RiskFlag"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1RiskFlagsByIdResolveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Closes the flag as <c>resolved</c> (acted on) or <c>dismissed</c> (false alarm). The note is required: it is the audit trail for why a fraud signal was waved through or acted on, and the change lands in the audit log naming your API key.
    /// <para>
    /// <b>Scope:</b> <c>write</c>
    /// </para>
    /// </remarks>
    public Task<RiskFlag> PostV1RiskFlagsByIdResolve(PostV1RiskFlagsByIdResolveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/risk_flags/{id}/resolve"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RiskFlag>(),
            PostV1RiskFlagsByIdResolveError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Resolve a risk flag
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RiskFlag"/> of <see cref="PostV1RiskFlagsByIdResolveError"/> instance.</returns>
    /// <remarks>
    /// Closes the flag as <c>resolved</c> (acted on) or <c>dismissed</c> (false alarm). The note is required: it is the audit trail for why a fraud signal was waved through or acted on, and the change lands in the audit log naming your API key.
    /// <para>
    /// <b>Scope:</b> <c>write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<RiskFlag, PostV1RiskFlagsByIdResolveError>> PostV1RiskFlagsByIdResolveAsResult(PostV1RiskFlagsByIdResolveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/risk_flags/{id}/resolve"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RiskFlag>(),
            PostV1RiskFlagsByIdResolveError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
