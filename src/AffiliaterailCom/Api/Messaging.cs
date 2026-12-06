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
using AffiliaterailCom.Requests.Messaging;

namespace AffiliaterailCom.Api;

public sealed class Messaging
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Messaging(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List campaigns
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CampaignList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1CampaignsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Newest first, with delivery stats. Drafts are composed in the dashboard.
    /// <para>
    /// <b>Scope:</b> <c>read</c>
    /// </para>
    /// </remarks>
    public Task<CampaignList> GetV1Campaigns(GetV1CampaignsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/campaigns"),
            [],
            [new Param("program_id", request.ProgramId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CampaignList>(),
            GetV1CampaignsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Campaign"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1CampaignsByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Scope:</b> <c>read</c>
    /// </remarks>
    public Task<Campaign> GetV1CampaignsById(GetV1CampaignsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/campaigns/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("program_id", request.ProgramId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Campaign>(),
            GetV1CampaignsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List sequences
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SequenceList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1SequencesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Every sequence with its trigger, step count and enrolment counts.
    /// <para>
    /// <b>Scope:</b> <c>read</c>
    /// </para>
    /// </remarks>
    public Task<SequenceList> GetV1Sequences(GetV1SequencesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/sequences"),
            [],
            [new Param("program_id", request.ProgramId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SequenceList>(),
            GetV1SequencesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send a campaign
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Campaign"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1CampaignsByIdSendError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sends a draft or paused campaign now, to the audience saved on it: the audience is queued atomically and the sender runs exactly as the dashboard's Send button. Refused when nobody matches the audience or the campaign is not sendable from its current state.
    /// <para>
    /// <b>Scope:</b> <c>write</c>
    /// </para>
    /// </remarks>
    public Task<Campaign> PostV1CampaignsByIdSend(PostV1CampaignsByIdSendRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/campaigns/{id}/send"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Campaign>(),
            PostV1CampaignsByIdSendError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pause a sequence
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Sequence"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1SequencesByIdPauseError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Nobody is dropped: a paused sequence advances nobody, and resuming carries each partner on from the step they were on.
    /// <para>
    /// <b>Scope:</b> <c>write</c>
    /// </para>
    /// </remarks>
    public Task<Sequence> PostV1SequencesByIdPause(PostV1SequencesByIdPauseRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/sequences/{id}/pause"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Sequence>(),
            PostV1SequencesByIdPauseError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Resume a sequence
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Sequence"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1SequencesByIdResumeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Turns a paused sequence back on. Each enrolled partner carries on from the step they were on.
    /// <para>
    /// <b>Scope:</b> <c>write</c>
    /// </para>
    /// </remarks>
    public Task<Sequence> PostV1SequencesByIdResume(PostV1SequencesByIdResumeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/sequences/{id}/resume"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Sequence>(),
            PostV1SequencesByIdResumeError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
