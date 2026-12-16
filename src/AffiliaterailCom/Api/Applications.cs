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
using AffiliaterailCom.Requests.Applications;

namespace AffiliaterailCom.Api;

public sealed class Applications
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Applications(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List applications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApplicationList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1ApplicationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A real object with history: who applied, when, what they answered, who decided and why.
    /// <para>
    /// <b>Scope:</b> <c>read</c>
    /// </para>
    /// </remarks>
    public Task<ApplicationList> GetV1Applications(GetV1ApplicationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/applications"),
            [],
            [
                new Param("program_id", request.ProgramId),
                new Param("limit", request.Limit),
                new Param("starting_after", request.StartingAfter),
                new Param("ending_before", request.EndingBefore),
                new Param("expand[]", request.Expand),
                new Param("include[]", request.Include),
                new Param("status", request.Status),
                new Param("partner_id", request.PartnerId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApplicationList>(),
            GetV1ApplicationsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List applications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ApplicationList"/> of <see cref="GetV1ApplicationsError"/> instance.</returns>
    /// <remarks>
    /// A real object with history: who applied, when, what they answered, who decided and why.
    /// <para>
    /// <b>Scope:</b> <c>read</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<ApplicationList, GetV1ApplicationsError>> GetV1ApplicationsAsResult(GetV1ApplicationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/applications"),
            [],
            [
                new Param("program_id", request.ProgramId),
                new Param("limit", request.Limit),
                new Param("starting_after", request.StartingAfter),
                new Param("ending_before", request.EndingBefore),
                new Param("expand[]", request.Expand),
                new Param("include[]", request.Include),
                new Param("status", request.Status),
                new Param("partner_id", request.PartnerId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApplicationList>(),
            GetV1ApplicationsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve an application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Application"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1ApplicationsByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Scope:</b> <c>read</c>
    /// </remarks>
    public Task<Application> GetV1ApplicationsById(GetV1ApplicationsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/applications/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("expand[]", request.Expand), new Param("include[]", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Application>(),
            GetV1ApplicationsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve an application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Application"/> of <see cref="GetV1ApplicationsByIdError"/> instance.</returns>
    /// <remarks>
    /// <b>Scope:</b> <c>read</c>
    /// </remarks>
    public Task<ApiResult<Application, GetV1ApplicationsByIdError>> GetV1ApplicationsByIdAsResult(GetV1ApplicationsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/applications/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("expand[]", request.Expand), new Param("include[]", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Application>(),
            GetV1ApplicationsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Approve an application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Application"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1ApplicationsByIdApproveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The partner becomes active, the reviewer and time are recorded, <c>application.approved</c> and <c>affiliate.confirmed</c> fire, and the applicant gets the approval email with your overrides and sending domain. Refused when the application was already decided, or when your plan's revenue meter blocks new approvals.
    /// <para>
    /// <b>Scope:</b> <c>partners:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<Application> PostV1ApplicationsByIdApprove(PostV1ApplicationsByIdApproveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/applications/{id}/approve"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<Application>(),
            PostV1ApplicationsByIdApproveError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Approve an application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Application"/> of <see cref="PostV1ApplicationsByIdApproveError"/> instance.</returns>
    /// <remarks>
    /// The partner becomes active, the reviewer and time are recorded, <c>application.approved</c> and <c>affiliate.confirmed</c> fire, and the applicant gets the approval email with your overrides and sending domain. Refused when the application was already decided, or when your plan's revenue meter blocks new approvals.
    /// <para>
    /// <b>Scope:</b> <c>partners:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<Application, PostV1ApplicationsByIdApproveError>> PostV1ApplicationsByIdApproveAsResult(PostV1ApplicationsByIdApproveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/applications/{id}/approve"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<Application>(),
            PostV1ApplicationsByIdApproveError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reject an application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Application"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1ApplicationsByIdRejectError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The partner is declined and told why: your <c>reason</c> reaches them word for word, and a blank one falls back to the program's default sentence. <c>application.rejected</c> fires.
    /// <para>
    /// <b>Scope:</b> <c>partners:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<Application> PostV1ApplicationsByIdReject(PostV1ApplicationsByIdRejectRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/applications/{id}/reject"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Application>(),
            PostV1ApplicationsByIdRejectError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reject an application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Application"/> of <see cref="PostV1ApplicationsByIdRejectError"/> instance.</returns>
    /// <remarks>
    /// The partner is declined and told why: your <c>reason</c> reaches them word for word, and a blank one falls back to the program's default sentence. <c>application.rejected</c> fires.
    /// <para>
    /// <b>Scope:</b> <c>partners:write</c> (or <c>write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<Application, PostV1ApplicationsByIdRejectError>> PostV1ApplicationsByIdRejectAsResult(PostV1ApplicationsByIdRejectRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/applications/{id}/reject"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Application>(),
            PostV1ApplicationsByIdRejectError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
