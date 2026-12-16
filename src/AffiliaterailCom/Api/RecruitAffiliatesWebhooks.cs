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
using AffiliaterailCom.Requests.RecruitAffiliatesWebhooks;

namespace AffiliaterailCom.Api;

public sealed class RecruitAffiliatesWebhooks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal RecruitAffiliatesWebhooks(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete a webhook endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderWebhookDeleted"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteV1FinderWebhookEndpointsByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes the endpoint and its delivery log. You can't undo it.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderWebhookDeleted> DeleteV1FinderWebhookEndpointsById(DeleteV1FinderWebhookEndpointsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/webhook_endpoints/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<FinderWebhookDeleted>(),
            DeleteV1FinderWebhookEndpointsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a webhook endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderWebhookDeleted"/> of <see cref="DeleteV1FinderWebhookEndpointsByIdError"/> instance.</returns>
    /// <remarks>
    /// Deletes the endpoint and its delivery log. You can't undo it.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderWebhookDeleted, DeleteV1FinderWebhookEndpointsByIdError>> DeleteV1FinderWebhookEndpointsByIdAsResult(DeleteV1FinderWebhookEndpointsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/webhook_endpoints/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<FinderWebhookDeleted>(),
            DeleteV1FinderWebhookEndpointsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List webhook endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderWebhookEndpointPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderWebhookEndpointsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Your endpoints, oldest first. Secrets are never listed. The events and their payloads are on the webhooks docs page.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderWebhookEndpointPage> GetV1FinderWebhookEndpoints(GetV1FinderWebhookEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/webhook_endpoints"),
            [],
            [new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderWebhookEndpointPage>(),
            GetV1FinderWebhookEndpointsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List webhook endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderWebhookEndpointPage"/> of <see cref="GetV1FinderWebhookEndpointsError"/> instance.</returns>
    /// <remarks>
    /// Your endpoints, oldest first. Secrets are never listed. The events and their payloads are on the webhooks docs page.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderWebhookEndpointPage, GetV1FinderWebhookEndpointsError>> GetV1FinderWebhookEndpointsAsResult(GetV1FinderWebhookEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/webhook_endpoints"),
            [],
            [new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderWebhookEndpointPage>(),
            GetV1FinderWebhookEndpointsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a webhook endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderWebhookEndpoint"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderWebhookEndpointsByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </remarks>
    public Task<FinderWebhookEndpoint> GetV1FinderWebhookEndpointsById(GetV1FinderWebhookEndpointsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/webhook_endpoints/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderWebhookEndpoint>(),
            GetV1FinderWebhookEndpointsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a webhook endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderWebhookEndpoint"/> of <see cref="GetV1FinderWebhookEndpointsByIdError"/> instance.</returns>
    /// <remarks>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </remarks>
    public Task<ApiResult<FinderWebhookEndpoint, GetV1FinderWebhookEndpointsByIdError>> GetV1FinderWebhookEndpointsByIdAsResult(GetV1FinderWebhookEndpointsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/webhook_endpoints/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderWebhookEndpoint>(),
            GetV1FinderWebhookEndpointsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Recent deliveries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderWebhookDeliveryPage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetV1FinderWebhookEndpointsByIdDeliveriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The endpoint's last 50 deliveries, newest first, with the full request and response.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<FinderWebhookDeliveryPage> GetV1FinderWebhookEndpointsByIdDeliveries(GetV1FinderWebhookEndpointsByIdDeliveriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/webhook_endpoints/{id}/deliveries"),
            [new TemplateParam("id", request.Id)],
            [new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderWebhookDeliveryPage>(),
            GetV1FinderWebhookEndpointsByIdDeliveriesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Recent deliveries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderWebhookDeliveryPage"/> of <see cref="GetV1FinderWebhookEndpointsByIdDeliveriesError"/> instance.</returns>
    /// <remarks>
    /// The endpoint's last 50 deliveries, newest first, with the full request and response.
    /// <para>
    /// <b>Scope:</b> <c>finder:read</c> (or <c>finder:write</c>)
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderWebhookDeliveryPage, GetV1FinderWebhookEndpointsByIdDeliveriesError>> GetV1FinderWebhookEndpointsByIdDeliveriesAsResult(GetV1FinderWebhookEndpointsByIdDeliveriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/webhook_endpoints/{id}/deliveries"),
            [new TemplateParam("id", request.Id)],
            [new Param("limit", request.Limit), new Param("cursor", request.Cursor)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FinderWebhookDeliveryPage>(),
            GetV1FinderWebhookEndpointsByIdDeliveriesError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Replay a delivery
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderWebhookReplay"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderWebhookDeliveriesByIdReplayError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sends a past delivery again as a new one, with the same body and the same <c>webhook-id</c>, so a receiver that skips repeats stays safe. Deliveries from the last 30 days only.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderWebhookReplay> PostV1FinderWebhookDeliveriesByIdReplay(PostV1FinderWebhookDeliveriesByIdReplayRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/webhook_deliveries/{id}/replay"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<FinderWebhookReplay>(),
            PostV1FinderWebhookDeliveriesByIdReplayError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Replay a delivery
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderWebhookReplay"/> of <see cref="PostV1FinderWebhookDeliveriesByIdReplayError"/> instance.</returns>
    /// <remarks>
    /// Sends a past delivery again as a new one, with the same body and the same <c>webhook-id</c>, so a receiver that skips repeats stays safe. Deliveries from the last 30 days only.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderWebhookReplay, PostV1FinderWebhookDeliveriesByIdReplayError>> PostV1FinderWebhookDeliveriesByIdReplayAsResult(PostV1FinderWebhookDeliveriesByIdReplayRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/webhook_deliveries/{id}/replay"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<FinderWebhookReplay>(),
            PostV1FinderWebhookDeliveriesByIdReplayError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a webhook endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderWebhookEndpointWithSecret"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderWebhookEndpointsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A public https:// address, or a Slack incoming webhook address with <c>kind: "slack"</c>. The answer carries <c>secret</c> this once. A test key always makes a test endpoint.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderWebhookEndpointWithSecret> PostV1FinderWebhookEndpoints(PostV1FinderWebhookEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/webhook_endpoints"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderWebhookEndpointWithSecret>(),
            PostV1FinderWebhookEndpointsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a webhook endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderWebhookEndpointWithSecret"/> of <see cref="PostV1FinderWebhookEndpointsError"/> instance.</returns>
    /// <remarks>
    /// A public https:// address, or a Slack incoming webhook address with <c>kind: "slack"</c>. The answer carries <c>secret</c> this once. A test key always makes a test endpoint.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderWebhookEndpointWithSecret, PostV1FinderWebhookEndpointsError>> PostV1FinderWebhookEndpointsAsResult(PostV1FinderWebhookEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/webhook_endpoints"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderWebhookEndpointWithSecret>(),
            PostV1FinderWebhookEndpointsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Turn a webhook endpoint off or on
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderWebhookEndpoint"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderWebhookEndpointsByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <c>enabled: false</c> stops deliveries. Turn it back on and it gets what happens next. Events from while it was off aren't sent.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderWebhookEndpoint> PostV1FinderWebhookEndpointsById(PostV1FinderWebhookEndpointsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/webhook_endpoints/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderWebhookEndpoint>(),
            PostV1FinderWebhookEndpointsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Turn a webhook endpoint off or on
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderWebhookEndpoint"/> of <see cref="PostV1FinderWebhookEndpointsByIdError"/> instance.</returns>
    /// <remarks>
    /// <c>enabled: false</c> stops deliveries. Turn it back on and it gets what happens next. Events from while it was off aren't sent.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderWebhookEndpoint, PostV1FinderWebhookEndpointsByIdError>> PostV1FinderWebhookEndpointsByIdAsResult(PostV1FinderWebhookEndpointsByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/webhook_endpoints/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderWebhookEndpoint>(),
            PostV1FinderWebhookEndpointsByIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Rotate the signing secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderWebhookEndpointWithSecret"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderWebhookEndpointsByIdRotateSecretError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A new secret now. For 24 hours we sign with both, so you can swap at your own pace. The answer carries the new <c>secret</c> this once.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderWebhookEndpointWithSecret> PostV1FinderWebhookEndpointsByIdRotateSecret(PostV1FinderWebhookEndpointsByIdRotateSecretRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/webhook_endpoints/{id}/rotate_secret"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<FinderWebhookEndpointWithSecret>(),
            PostV1FinderWebhookEndpointsByIdRotateSecretError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Rotate the signing secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderWebhookEndpointWithSecret"/> of <see cref="PostV1FinderWebhookEndpointsByIdRotateSecretError"/> instance.</returns>
    /// <remarks>
    /// A new secret now. For 24 hours we sign with both, so you can swap at your own pace. The answer carries the new <c>secret</c> this once.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderWebhookEndpointWithSecret, PostV1FinderWebhookEndpointsByIdRotateSecretError>> PostV1FinderWebhookEndpointsByIdRotateSecretAsResult(PostV1FinderWebhookEndpointsByIdRotateSecretRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/webhook_endpoints/{id}/rotate_secret"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<FinderWebhookEndpointWithSecret>(),
            PostV1FinderWebhookEndpointsByIdRotateSecretError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send a test event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FinderWebhookTestResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostV1FinderWebhookEndpointsByIdTestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Sends one sample event to the endpoint now, once, and says what came back. It's marked <c>livemode: false</c> and isn't retried. It lands in the delivery log like any other.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<FinderWebhookTestResult> PostV1FinderWebhookEndpointsByIdTest(PostV1FinderWebhookEndpointsByIdTestRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/finder/webhook_endpoints/{id}/test"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderWebhookTestResult>(),
            PostV1FinderWebhookEndpointsByIdTestError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send a test event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FinderWebhookTestResult"/> of <see cref="PostV1FinderWebhookEndpointsByIdTestError"/> instance.</returns>
    /// <remarks>
    /// Sends one sample event to the endpoint now, once, and says what came back. It's marked <c>livemode: false</c> and isn't retried. It lands in the delivery log like any other.
    /// <para>
    /// <b>Scope:</b> <c>finder:write</c>
    /// </para>
    /// </remarks>
    public Task<ApiResult<FinderWebhookTestResult, PostV1FinderWebhookEndpointsByIdTestError>> PostV1FinderWebhookEndpointsByIdTestAsResult(PostV1FinderWebhookEndpointsByIdTestRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/finder/webhook_endpoints/{id}/test"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<FinderWebhookTestResult>(),
            PostV1FinderWebhookEndpointsByIdTestError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
